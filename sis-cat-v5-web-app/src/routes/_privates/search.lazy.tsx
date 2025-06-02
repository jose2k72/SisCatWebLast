"use client"

import { createLazyFileRoute } from "@tanstack/react-router"
import { SearchPage } from "@/components/property/page"

export const Route = createLazyFileRoute("/_privates/search")({
  component: SearchPage,
})
