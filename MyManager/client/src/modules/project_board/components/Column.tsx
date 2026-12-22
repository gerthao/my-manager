import { useDroppable } from "@dnd-kit/react"
import { CollisionPriority } from "@dnd-kit/abstract"

export function Column({ children, id }: { children: any; id: string }) {
  const { isDropTarget, ref } = useDroppable({
    id,
    type: "column",
    accept: "item",
    collisionPriority: CollisionPriority.Low,
  })
  const style = isDropTarget ? { background: "#00000030" } : undefined

  return (
    <div
      className="Column"
      ref={ref}
      style={{ ...style, display: "flex", flexDirection: "column" }}
    >
      {children}
    </div>
  )
}
