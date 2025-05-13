import Map from "ol/Map";
import View from "ol/View";
import "ol/ol.css";
import { useEffect, useRef, useState } from "react";
import {
  Attribution,
  FullScreen,
  Rotate,
  ScaleLine,
  defaults,
} from "ol/control";
import TileLayer from "ol/layer/Tile";
import mapConfig from "../config.json";
import OSM from "ol/source/OSM";
import { Vector as VectorSource } from "ol/source";
import { Vector as VectorLayer } from "ol/layer";
import { Style, Fill, Stroke, Circle, Icon } from "ol/style";
import Feature from "ol/Feature";
import { Draw } from "ol/interaction";
import { Polygon } from "ol/geom";
import { useConfig } from "@/lib/config";

// Constantes y variables globales necesarias
const WEB_MERCATOR_COORDINATE_SYSTEM_ID = "EPSG:4326";
const geojsonObject = mapConfig.geojsonObject;
let cartoMap: Map;
let isfenceActive = false;
let Fence: Draw;
const ortoName = "2024";

// Definición de estilos
const hoverStyle = new Style({
  fill: new Fill({
    color: "rgba(255, 255, 255)",
  }),
  stroke: new Stroke({
    color: "rgba(255, 255, 255)",
    width: 2,
  }),
});

const selectionStyles: { [key: string]: Style } = {
  route: new Style({
    stroke: new Stroke({
      width: 8,
      color: "white",
    }),
  }),
  icon: new Style({
    image: new Icon({
      anchor: [0.5, 1],
      src: "data/icon.png",
    }),
  }),
  geoMarker: new Style({
    image: new Circle({
      radius: 7,
      fill: new Fill({ color: "black" }),
      stroke: new Stroke({
        color: "white",
        width: 2,
      }),
    }),
  }),
  bigGeoMarker: new Style({
    image: new Circle({
      radius: 12,
      fill: new Fill({ color: "grey" }),
      stroke: new Stroke({
        color: "white",
        width: 2,
      }),
    }),
  }),
};

// Fuente y capa para la cerca
const fenceSource = new VectorSource({ wrapX: false });
const fenceLayer = new VectorLayer({
  source: fenceSource,
});

// Features para la selección
const geoMarker = new Feature({
  type: "geoMarker",
});

const bigGeoMarker = new Feature({
  type: "bigGeoMarker",
});

const boxMarker = new Feature({
  type: "route",
});

// Capa de selección
const selectionLayer = new VectorLayer({
  source: new VectorSource({
    features: [geoMarker, bigGeoMarker, boxMarker],
  }),
  style: function (feature) {
    return selectionStyles[feature.get("type")];
  },
});

/**
 * Elimina la cerca del mapa
 */
export function removeFence(): void {
  fenceSource.clear();
  isfenceActive = false;
}

/**
 * Recupera los datos dentro de la cerca dibujada
 */
export async function fetchData() {
  try {
    const fenceFeature = fenceSource.getFeatures()[0] as Feature<Polygon>;
    if (!fenceFeature) {
      console.error("No hay cerca dibujada");
      return [];
    }

    const coordinatesStr =
      fenceFeature.getGeometry()?.getCoordinates()?.toString() ?? "";

    // Obtener MAP_URL desde el objeto guardado en el mapa
    const mapUrl = cartoMap.get('mapUrl');
    if (!mapUrl) {
      console.error("No se encontró la URL del mapa");
      return [];
    }

    // El layername es el nombre de la capa cartográfica configurada,
    // El layer es el ID de la capa en la base de datos
    // El fence es el polígono dibujado en el mapa
    const response = await fetch(
      `${mapUrl}Search/FindGeoElesFromLayerByFence?layerName=Cartografia&layer=24&fence=${coordinatesStr}`,
      {
        method: "GET",
      }
    );
    
    if (response.ok) {
      const result = await response.json();
      return result.map((item: { LtnId: number }) => item.LtnId);
    }
    return [];
  } catch (error) {
    console.error("Error fetching data:", error);
    return [];
  }
}

/**
 * Activa la herramienta de dibujo de cercas en el mapa
 */
export function addFence(): void {
  isfenceActive = true;
  removeFence();
  Fence = new Draw({
    source: fenceSource,
    type: "Polygon",
  });

  Fence.on("drawend", () => {
    cartoMap.removeInteraction(Fence);
    isfenceActive = false;
  });

  cartoMap.addInteraction(Fence);
}

/**
 * Componente principal del mapa
 */
const MapPane = () => {
  const mapTargetElement = useRef<HTMLDivElement>(null);
  const [map, setMap] = useState<Map>();
  const { data: config, isLoading } = useConfig();

  useEffect(() => {
    if (!config?.MAP_URL || !mapTargetElement.current) return;

    // Crear capas con la URL dinámica de la configuración
    const ortoLayer = new TileLayer({
      source: new OSM({
        maxZoom: 22,
        url: `${config.MAP_URL}Tile/GetNamedECWTileFromUTM?z={z}&x={x}&y={y}&ortoName=${ortoName}&tileSize=256`,
      }),
    });

    const cartoFromPool = new TileLayer({
      source: new OSM({
        maxZoom: 22,
        url: `${config.MAP_URL}Tile/GetCartoFromPool?z={z}&x={x}&y={y}&layerName=Cartografia&tileSize=256&filter=`,
      }),
    });

    // Crear el mapa OpenLayers
    cartoMap = new Map({
      layers: [ortoLayer, cartoFromPool, fenceLayer, selectionLayer],
      view: new View({
        center: [-9603373.432113275, 1361581.5337241674],
        zoom: 17,
        maxZoom: 22,
      }),
      controls: defaults({ attribution: false }).extend([
        new Attribution({
          collapsed: true,
          collapsible: true,
        }),
        new FullScreen(),
        new ScaleLine(),
        new Rotate(),
      ]),
    });

    // Guardar la URL del mapa en el objeto del mapa para acceder desde fetchData
    cartoMap.set('mapUrl', config.MAP_URL);

    // Establecer el elemento del DOM donde se mostrará el mapa
    cartoMap.setTarget(mapTargetElement.current);
    setMap(cartoMap);

    // Limpieza al desmontar
    return () => cartoMap.setTarget("");
  }, [config?.MAP_URL]); // Solo se ejecuta cuando cambia la URL del mapa en la configuración

  if (isLoading) {
    return <div>Cargando mapa...</div>;
  }

  return (
    <div
      ref={mapTargetElement}
      className="map"
      style={{ width: "100%", height: "100vh", padding: 2 }}
    ></div>
  );
};

export default MapPane;
