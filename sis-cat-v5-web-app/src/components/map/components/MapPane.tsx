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
import { Vector as VectorSource } from "ol/source.js";
import { Vector as VectorLayer } from "ol/layer.js";
import { Style, Fill, Stroke } from "ol/style.js";
import { Circle, Icon } from "ol/style.js";
import Feature from "ol/Feature.js";
import { Draw } from "ol/interaction";
import { Polygon } from "ol/geom";

const WEB_MERCATOR_COORDINATE_SYSTEM_ID = "EPSG:4326";
const geojsonObject = mapConfig.geojsonObject;
let cartoMap: Map;

let isfenceActive = false;
// let mapServerBase = "http://76.233.87.163:60950/";
const mapServerBase = "https://visor.cadicconsultores.com/WebTileServer/";
const ortoName = "2024";

let Fence: Draw;

const ortoLayer = new TileLayer({
  source: new OSM({
    maxZoom: 22,
    // este localhost : 7561 deberia venir de alguna configuracion y ademas en este en particular el nombre de la orto puede salir de un drop down
    url: mapServerBase + "Tile/GetNamedECWTileFromUTM?z={z}&x={x}&y={y}&ortoName=" + ortoName + "&tileSize=256",
  }),
});

const cartoFromPool = new TileLayer({
  source: new OSM({
    maxZoom: 22,
    // este localhost : 7561 deberia venir de alguna configuracion
    url: mapServerBase + "Tile/GetCartoFromPool?z={z}&x={x}&y={y}&layerName=Cartografia&tileSize=256&filter=",
  }),
});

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
const fenceSource = new VectorSource({ wrapX: false });

const fenceLayer = new VectorLayer({
  source: fenceSource,
});

const geoMarker = new Feature({
  type: "geoMarker",
});

const bigGeoMarker = new Feature({
  type: "bigGeoMarker",
});

const boxMarker = new Feature({
  type: "route",
});

const selectionLayer = new VectorLayer({
  source: new VectorSource({
    features: [geoMarker, bigGeoMarker, boxMarker],
  }),
  style: function (feature) {
    return selectionStyles[feature.get("type")];
  },
});

export function removeFence(): void {
  fenceSource.clear();
  isfenceActive = false;
}

export async function fetchData() {
  try {
    const fenceFeature = fenceSource.getFeatures()[0] as Feature<Polygon>;

    const coordinatesStr =
      fenceFeature.getGeometry()?.getCoordinates()?.toString() ?? "";

    //el layername es el nombre de la capa decartografica configurada,
    //el layer es el id de la capa en la base de datos
    //el fence es el poligono que se dibujo en el mapa
    const response = await fetch(
      "http://76.233.87.163:60950/Search/FindGeoElesFromLayerByFence?layerName=Cartografia&layer=24&fence=" + coordinatesStr,
      {
        method: "GET",
      }
    );
    if(response.ok) {
      const result = await response.json();
      //aqui viene una lista de geoeleresult que son los elementos que estan dentro del poligono

      return result.map((item: any) => item.LtnId as number)
    }
  } catch (error) {
    console.error("Error fetching data:", error);
  }
}

export function addFence(): void {
  isfenceActive = true;
  removeFence();
  Fence = new Draw({
    source: fenceSource,
    type: "Polygon",
  });

  Fence.on("drawend", (evt) => {
    cartoMap.removeInteraction(Fence);
    isfenceActive = false;
  });

  cartoMap.addInteraction(Fence);
}

const MapPane = () => {
  const mapTargetElement = useRef<HTMLDivElement>(null);
  const [map, setMap] = useState<Map>();

  useEffect(() => {
    // Create OpenLayers map so we can display it to the user.
    cartoMap = new Map({
      // The collection of layers associated with this map.
      layers: [ortoLayer, cartoFromPool, fenceLayer],
      /* The map's view allows to specify the center,
       * zoom, resolution, and rotation of the map.
       */
      view: new View({
        center: [-9603373.432113275, 1361581.5337241674],
        zoom: 17,
        maxZoom: 22,
      }),
      /* The map's default controls is a visible widget with a DOM
       * element in a fixed position on the map.
       */
      controls: defaults({ attribution: false }).extend([
        new Attribution({
          collapsed: true,
          collapsible: true,
        }),
        // Add a fullscreen button control to the map.
        new FullScreen(),
        // Add scale line control to the map.
        new ScaleLine(),
        // Add a reset rotation button control to the map.
        new Rotate(),
      ]),
    });

    // Set the Initialized map to the map target element.
    cartoMap.setTarget(mapTargetElement.current || "");
    // Set the current map, so we can continue working with it.
    setMap(cartoMap);

    /* We set map target to "undefined", an empty string to represent a
     * nonexistent HTML element ID, when the React component is unmounted.
     * This prevents multiple maps being added to the map container on a
     * re-render.
     */
    return () => cartoMap.setTarget("");
  }, []);

  return (
    <div
      ref={mapTargetElement}
      className="map"
      style={{ width: "100%", height: "100vh", padding: 2 }}
    ></div>
  );
};

export default MapPane;
