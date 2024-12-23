import { createLazyFileRoute } from '@tanstack/react-router'

export const Route = createLazyFileRoute('/_privates/statics')({
  component: RouteComponent,
})

function RouteComponent() {
  return <div>Error "/_privates/statics"!</div>
}
