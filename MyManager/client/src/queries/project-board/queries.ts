import { queryOptions, useQuery, type UseQueryResult } from "@tanstack/react-query"
import type {
  Api,
  GetBoardByIdResponse,
  ListBoardsResponse,
  ListColumnsResponse,
} from "../../api/gen/Api.ts"

export const useListBoardsQuery = (
  api: Api<unknown>,
): UseQueryResult<ListBoardsResponse[], Error> => {
  const options = queryOptions({
    queryKey: ["boards"],
    queryFn: async ({ signal }) => {
      const response = await api.boards.listBoards({}, { signal })

      if (response.error) throw response.error
      return response.data
    },
    staleTime: 30_000,
  })

  return useQuery(options)
}

export const useGetBoardByIdQuery = (
  api: Api<unknown>,
  boardId: number | string,
): UseQueryResult<GetBoardByIdResponse, Error> => {
  const options = queryOptions({
    queryKey: ["boards", boardId],
    queryFn: async ({ signal }) => {
      const response = await api.boards.getBoardById(boardId, { signal })

      if (response.error) throw response.error
      return response.data
    },
    staleTime: 30_000,
  })

  return useQuery(options)
}

export const useListColumnsByBoardIdQuery = (
  api: Api<unknown>,
  boardId: string | number,
): UseQueryResult<ListColumnsResponse[], Error> =>
  useQuery({
    queryKey: ["board", boardId, "columns"],
    queryFn: async () => {
      const { data } = await api.columns.listColumns(boardId)

      return data
    },
    staleTime: 30_000,
  })
