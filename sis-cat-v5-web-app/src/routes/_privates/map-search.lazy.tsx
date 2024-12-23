import { createLazyFileRoute } from '@tanstack/react-router'

export const Route = createLazyFileRoute('/_privates/map-search')({
  component: RouteComponent,
})

function RouteComponent() {
  return <div>Error "/_privates/map-search"!</div>
}
