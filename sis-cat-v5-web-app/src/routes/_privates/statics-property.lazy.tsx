import { createLazyFileRoute } from '@tanstack/react-router'

export const Route = createLazyFileRoute('/_privates/statics-property')({
  component: RouteComponent,
})

function RouteComponent() {
  return <div>Error "/_privates/statics-property'"!</div>
}
