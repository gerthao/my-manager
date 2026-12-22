import { useSortable } from "@dnd-kit/react/sortable"
import { Card, CardActions, CardBody, CardContent, CardTitle } from "../../../components/card.tsx"

export function Item({ id, index, column }: { id: string; index: number; column: string }) {
  const { ref, isDragging } = useSortable({
    id,
    index,
    type: "item",
    accept: "item",
    group: column,
  })

  return (
    <Card ref={ref} data-dragging={isDragging}>
      <CardBody>
        <CardTitle>{id}</CardTitle>
        <CardContent>Add something here</CardContent>
        <CardActions></CardActions>
      </CardBody>
    </Card>
  )
}
