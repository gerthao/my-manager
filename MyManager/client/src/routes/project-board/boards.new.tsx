import { createFileRoute } from "@tanstack/react-router"
import { CreateBoardForm } from "./-createBoardForm.tsx"

export const Route = createFileRoute("/project-board/boards/new")({
  component: CreateBoardComponent,
})

function CreateBoardComponent() {
  return (
    <div className="wrapper">
      <div>
        <h1>New Board</h1>
        <CreateBoardForm />
      </div>
    </div>
  )
}
