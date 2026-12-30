import { useDroppable } from "@dnd-kit/react"
import type { ListBoardsResponse, ListColumnsResponse } from "../../../api/gen/Api"
import { CollisionPriority } from "@dnd-kit/abstract"
import { useSortable } from "@dnd-kit/react/sortable"
import { Card, CardBody, CardTitle } from "../../../components/card.tsx"

export function ColumnCard({ column, children }: { column: ListColumnsResponse; children: any }) {
  //   const { isDropTarget, ref } = useDroppable({
  //     id: column.columnId,
  //     type: "column",
  //     accept: "item",
  //     collisionPriority: CollisionPriority.Low,
  //   })
  //
  //   const style = isDropTarget ? { background: "#00000030" } : undefined

  const { ref, isDragging, isDropTarget } = useSortable({
    id: column.columnId,
    index: Number.parseInt(column.position.toLocaleString()),
    type: "item",
    accept: "item",
    group: column.columnId,
  })

  return (
    <Card
      ref={ref}
      data-dragging={isDragging}
      data-dropping={isDropTarget}
      id={column.columnId.toLocaleString()}
      className="board-card"
      style={{ backgroundColor: "var(--color-neutral-0)" }}
      size={"300px"}
    >
      <CardBody>
        <CardTitle>{column.name}</CardTitle>
        <div>{children}</div>
      </CardBody>
    </Card>
  )
}
