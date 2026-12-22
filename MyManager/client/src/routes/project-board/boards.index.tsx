import { createFileRoute, Link } from "@tanstack/react-router"
import { Plus } from "iconoir-react"
import { Card, CardBody, CardContent } from "../../components/card.tsx"
import { useListBoardsQuery } from "../../queries/project-board/queries.ts"

export const Route = createFileRoute("/project-board/boards/")({
  component: ListBoardsComponent,
  head: () => ({
    meta: [{ title: "Boards: MyManager.Client" }],
  }),
})

function ListBoardsComponent() {
  const { projectBoardApi } = Route.useRouteContext()
  const { isPending, error, data } = useListBoardsQuery(projectBoardApi)

  if (isPending) return "Loading..."

  if (error) return "An error has occurred: " + error.message

  return (
    <div className="wrapper">
      <h1>Boards</h1>

      <div
        style={{
          display: "grid",
          gap: "1rem",
          gridTemplateColumns: "repeat(auto-fit, minmax(200px, 1fr))",
        }}
      >
        {data.map((board) => (
          <Card key={board.boardId}>
            <Link
              className="card-link"
              to={`/project-board/boards/$boardId/$slug`}
              params={{
                boardId: board.boardId.toString(),
                slug: board.slug,
              }}
            >
              <CardBody>
                <CardContent>{board.name}</CardContent>
              </CardBody>
            </Link>
          </Card>
        ))}
        <Card>
          <Link className="card-link" to="/project-board/boards/new">
            <CardBody>
              <CardContent>
                <span
                  style={{
                    display: "flex",
                    alignItems: "center",
                    gap: "0.5ch",
                  }}
                >
                  <Plus />
                  Add a board
                </span>
              </CardContent>
            </CardBody>
          </Link>
        </Card>
      </div>
    </div>
  )
}
