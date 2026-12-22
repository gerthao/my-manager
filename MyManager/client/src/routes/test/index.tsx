import { createFileRoute } from "@tanstack/react-router"
import { useState } from "react"
import { DragDropProvider } from "@dnd-kit/react"
import { move } from "@dnd-kit/helpers"
import { Column } from "../../modules/project_board/components/Column.tsx"
import { Item } from "../../modules/project_board/components/Item.tsx"

export const Route = createFileRoute("/test/")({
  component: RouteComponent,
})

function RouteComponent() {
  const [items, setItems] = useState({
    A: ["A0", "A1", "A2"],
    B: ["B0", "B1"],
    C: [],
  })

  return (
    <DragDropProvider
      onDragOver={(event) => {
        setItems((items) => move(items, event))
      }}
    >
      <div className="Root" style={{ display: "flex", gap: "8px", flexDirection: "row" }}>
        {Object.entries(items).map(([column, items]) => (
          <Column key={column} id={column}>
            {items.map((id, index) => (
              <Item key={id} id={id} index={index} column={column} />
            ))}
          </Column>
        ))}
      </div>
    </DragDropProvider>
  )
}
