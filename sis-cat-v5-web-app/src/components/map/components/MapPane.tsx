import React, {
  useEffect,
  useRef,
  useState,
  forwardRef,
  useImperativeHandle,
} from "react";
import { Map as OlMap, View as OlView } from "ol";
import { Draw as OlDraw } from "ol/interaction";
import { Polygon as OlPolygon } from "ol/geom";
import OlFeature from "ol/Feature";
import { OSM as OlOSM } from "ol/source";
import {
  Attribution as OlAttribution,
  FullScreen as OlFullScreen,
  ScaleLine as OlScaleLine,
  Rotate as OlRotate,
  defaults as defaultControls,
} from "ol/control";

import {
  Map,
  View,
  TileLayer,
  VectorLayer,
} from "react-openlayers";
import "react-openlayers/dist/index.css"; // Or your specific CSS path

import { loadConfig } from "@/lib/config";
import { AppConfig } from "@/lib/types/config";
import {
  fenceSource, // Re-using the existing source
  selectionStyles,
  geoMarkerFeature,
  bigGeoMarkerFeature,
  boxMarkerFeature,
} from "../map-utils";
import VectorSource from "ol/source/Vector";

const ORTO_NAME = "2024";

export interface MapPaneHandles {
  addFence: () => void;
  removeFence: () => void;
  fetchDataFromFence: () => Promise<number[] | undefined>;
}

interface MapPaneProps {
  onMapReady?: (isReady: boolean) => void;
}

const MapPane = forwardRef<MapPaneHandles, MapPaneProps>(
  ({ onMapReady }, ref) => {
    const [currentMapUrl, setCurrentMapUrl] = useState<string | undefined>();
    const [mapInstance, setMapInstance] = useState<OlMap | undefined>();
    const drawInteractionRef = useRef<OlDraw | null>(null);

    // Effect to load map configuration
    useEffect(() => {
      const loadMapConfig = async () => {
        try {
          const config: AppConfig = await loadConfig();
          if (config.MAP_URL) {
            setCurrentMapUrl(config.MAP_URL);
            onMapReady?.(true);
          } else {
            console.error("MAP_URL is not defined in configuration.");
            onMapReady?.(false);
          }
        } catch (error) {
          console.error("Failed to load map configuration:", error);
          onMapReady?.(false);
        }
      };
      loadMapConfig();

      return () => {
        onMapReady?.(false); // Signal map is no longer ready on unmount
      };
    }, [onMapReady]);

    useImperativeHandle(ref, () => ({
      addFence: () => {
        if (!mapInstance) {
          console.error("Map not initialized yet for addFence.");
          return;
        }
        // Remove existing draw interaction first
        if (drawInteractionRef.current) {
          mapInstance.removeInteraction(drawInteractionRef.current);
        }
        fenceSource.clear(); // Clear previous polygons

        const newDrawInteraction = new OlDraw({
          source: fenceSource,
          type: "Polygon",
        });

        newDrawInteraction.on("drawend", () => {
          if (mapInstance && drawInteractionRef.current) {
            mapInstance.removeInteraction(drawInteractionRef.current);
            // Keep the interaction in ref to indicate it was added,
            // but it's effectively finished for this draw.
          }
        });

        mapInstance.addInteraction(newDrawInteraction);
        drawInteractionRef.current = newDrawInteraction;
      },
      removeFence: () => {
        if (mapInstance && drawInteractionRef.current) {
          mapInstance.removeInteraction(drawInteractionRef.current);
          drawInteractionRef.current = null;
        }
        fenceSource.clear();
      },
      fetchDataFromFence: async () => {
        if (!currentMapUrl) {
          console.error("Map URL not loaded for fetchDataFromFence.");
          return undefined;
        }
        const fenceFeature = fenceSource.getFeatures()[0] as OlFeature<OlPolygon>;
        if (!fenceFeature) {
          console.warn("No fence drawn for fetchDataFromFence.");
          return undefined;
        }
        const coordinates = fenceFeature.getGeometry()?.getCoordinates();
        if (!coordinates) {
          console.warn("No coordinates in fence for fetchDataFromFence.");
          return undefined;
        }
        const coordinatesStr = coordinates.toString();
        try {
          const response = await fetch(
            `${currentMapUrl}Search/FindGeoElesFromLayerByFence?layerName=Cartografia&layer=24&fence=${coordinatesStr}`,
            { method: "GET" }
          );
          if (response.ok) {
            const result = await response.json();
            return result.map((item: { LtnId: number }) => item.LtnId);
          } else {
            console.error("Error fetching data from fence:", response.statusText);
            return undefined;
          }
        } catch (error) {
          console.error("Error fetching data from fence:", error);
          return undefined;
        }
      },
    }));

    // This ref will capture the OpenLayers Map instance from the react-openlayers <Map> component
    const mapRef = useRef<OlMap | null>(null);

    useEffect(() => {
        if (mapRef.current) {
            setMapInstance(mapRef.current);
        }
    }, [mapRef.current]); // Update mapInstance when mapRef.current changes


    if (!currentMapUrl) {
      return <div>Loading map configuration...</div>; // Or some other loading indicator
    }

    // Define sources for layers
    const ortoSource = new OlOSM({
      maxZoom: 22,
      url: `${currentMapUrl}Tile/GetNamedECWTileFromUTM?z={z}&x={x}&y={y}&ortoName=${ORTO_NAME}&tileSize=256`,
    });

    const cartoSource = new OlOSM({
      maxZoom: 22,
      url: `${currentMapUrl}Tile/GetCartoFromPool?z={z}&x={x}&y={y}&layerName=Cartografia&tileSize=256&filter=`,
    });

    const selectionLayerSource = new VectorSource({
        features: [geoMarkerFeature, bigGeoMarkerFeature, boxMarkerFeature],
    });


    return (
      <Map
        ref={mapRef} // Use ref to get the ol/Map instance
        controls={defaultControls({ attribution: false }).extend([
          new OlAttribution({ collapsed: true, collapsible: true }),
          new OlFullScreen(),
          new OlScaleLine(),
          new OlRotate(),
        ])}
        interactions={[]} // Start with default interactions, draw is added manually
        style={{ width: "100%", height: "100vh" }}
      >
        <View center={[-9603373.432113275, 1361581.5337241674]} zoom={17} maxZoom={22} />
        <TileLayer source={ortoSource} />
        <TileLayer source={cartoSource} />
        <VectorLayer source={fenceSource} />
        <VectorLayer 
            source={selectionLayerSource} 
            style={(feature) => selectionStyles[feature.get("type") as string]}
        />
      </Map>
    );
  }
);

MapPane.displayName = "MapPane";
export default MapPane;
