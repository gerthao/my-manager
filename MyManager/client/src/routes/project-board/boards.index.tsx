import {createFileRoute, Link} from "@tanstack/react-router"
import {useQuery} from "@tanstack/react-query"
import {Plus} from "iconoir-react"
import type {ListBoardsResponse} from "../../api/Api.ts"
import {Card, CardBody, CardContent} from "../../components/card.tsx"

export const Route = createFileRoute("/project-board/boards/")({
    component: ListBoardsComponent,
    head: () => ({
        meta: [{title: "Boards: MyManager.Client"}],
    }),
})

function ListBoardsComponent() {
    const {isPending, error, data} = useQuery({
        queryKey: ["boards"],
        queryFn: () =>
            fetch("/api/project-board/boards")
                .then((res) => res.json())
                .then((json) => json as ListBoardsResponse[]),
    })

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
                  <Plus/>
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
