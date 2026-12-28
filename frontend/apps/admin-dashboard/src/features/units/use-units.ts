import { unwrap, type Schemas } from "@bs/api-client";
import { useQuery, keepPreviousData } from "@tanstack/react-query";
import { useApi } from "@/shared/use-api";

type Filters = {
  page: number;
  pageSize?: number;
  search?: string;
  propertyId?: string;
  type?: Schemas["UnitType"];
  physicalStatus?: Schemas["PhysicalStatus"];
  availabilityStatus?: Schemas["AvailabilityStatus"];
  commercialStatus?: Schemas["CommercialStatus"];
  publicationStatus?: Schemas["PublicationStatus"];
};

export function useUnits(filters: Filters) {
  const api = useApi();
  return useQuery({
    queryKey: ["units", filters],
    queryFn: () => unwrap(api.GET("/api/v1/units", {
        params: {
          query: {
            Page: filters.page,
            PageSize: filters.pageSize,
            Search: filters.search || undefined,
            PropertyId: filters.propertyId || undefined,
            Type: filters.type,
            PhysicalStatus: filters.physicalStatus,
            AvailabilityStatus: filters.availabilityStatus,
            CommercialStatus: filters.commercialStatus,
            PublicationStatus: filters.publicationStatus,
          },
        },
      })),
    placeholderData: keepPreviousData,
  });
}
