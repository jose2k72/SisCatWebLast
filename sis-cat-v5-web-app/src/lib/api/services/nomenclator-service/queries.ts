import { useQuery } from "@tanstack/react-query";
import { NomenclatorService } from "./nomenclator-service";

export const STATES_QUERY_KEY = "STATES_QUERY_KEY";
export const NEIGHBORHOODS_QUERY_KEY = "NEIGHBORHOODS_QUERY_KEY";
export const BLOCKS_QUERY_KEY = "BLOCKS_QUERY_KEY";

export function useNomenclatorStates() {
    return useQuery({
        queryKey: [STATES_QUERY_KEY],
        queryFn: NomenclatorService.getStates,
        staleTime: 1000 * 60 * 60, // 1 hora
    });
}

export function useNomenclatorNeighborhoods() {
    return useQuery({
        queryKey: [NEIGHBORHOODS_QUERY_KEY],
        queryFn: NomenclatorService.getNeighborhoods,
        staleTime: 1000 * 60 * 60, // 1 hora
    });
}

export function useNomenclatorBlocks() {
    return useQuery({
        queryKey: [BLOCKS_QUERY_KEY],
        queryFn: NomenclatorService.getBlocks,
        staleTime: 1000 * 60 * 60, // 1 hora
    });
}