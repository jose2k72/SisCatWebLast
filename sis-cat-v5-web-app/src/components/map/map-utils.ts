import Feature from "ol/Feature.js";
import { Vector as VectorSource } from "ol/source.js";
import { Circle, Fill, Icon, Stroke, Style } from "ol/style.js";
import TileLayer from "ol/layer/Tile";
import OSM from "ol/source/OSM";
import { Vector as VectorLayer } from "ol/layer.js";
import { Geometry, Polygon } from "ol/geom";

export const WEB_MERCATOR_COORDINATE_SYSTEM_ID = "EPSG:4326"; // Example, if needed elsewhere

export const hoverStyle = new Style({
  fill: new Fill({
    color: "rgba(255, 255, 255)",
  }),
  stroke: new Stroke({
    color: "rgba(255, 255, 255)",
    width: 2,
  }),
});

export const selectionStyles: { [key: string]: Style } = {
  route: new Style({
    stroke: new Stroke({
      width: 8,
      color: "white",
    }),
  }),
  icon: new Style({
    image: new Icon({
      anchor: [0.5, 1],
      src: "data/icon.png", // Ensure this path is correct or handle dynamically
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

export const fenceSource = new VectorSource({ wrapX: false });

export const geoMarkerFeature = new Feature({ type: "geoMarker" });
export const bigGeoMarkerFeature = new Feature({ type: "bigGeoMarker" });
export const boxMarkerFeature = new Feature({ type: "route" });

export const createOrtoLayer = (mapBaseUrl: string, ortoName: string) =>
  new TileLayer({
    source: new OSM({
      maxZoom: 22,
      url: `${mapBaseUrl}Tile/GetNamedECWTileFromUTM?z={z}&x={x}&y={y}&ortoName=${ortoName}&tileSize=256`,
    }),
  });

export const createCartoFromPoolLayer = (mapBaseUrl: string) =>
  new TileLayer({
    source: new OSM({
      maxZoom: 22,
      url: `${mapBaseUrl}Tile/GetCartoFromPool?z={z}&x={x}&y={y}&layerName=Cartografia&tileSize=256&filter=`,
    }),
  });

export const createFenceVectorLayer = (source: VectorSource<Feature<Geometry>>) =>
  new VectorLayer({
    source: source,
  });

export const createSelectionVectorLayer = () =>
  new VectorLayer({
    source: new VectorSource({
      features: [geoMarkerFeature, bigGeoMarkerFeature, boxMarkerFeature],
    }),
    style: function (feature) {
      return selectionStyles[feature.get("type") as string];
    },
  });
