import { useMutation, type UseMutationResult } from "@tanstack/react-query"
import {
  Api,
  type CreateBoardRequestBody,
  type CreateBoardResponse,
  type CreateColumnBody,
  type CreateColumnResponse,
  type ProblemDetails,
  type ValidationProblemDetails,
} from "../../api/gen/Api.ts"

export const useCreateBoardMutation = (
  api: Api<unknown>,
): UseMutationResult<
  CreateBoardResponse,
  ProblemDetails | ValidationProblemDetails,
  CreateBoardRequestBody
> =>
  useMutation({
    mutationFn: async (board: CreateBoardRequestBody) => {
      const response = await api.boards.createBoard(board)
      if (!response.ok) throw response.error
      return response.data
    },
  })

export const useCreateColumnMutation = (
  api: Api<unknown>,
): UseMutationResult<
  CreateColumnResponse,
  ProblemDetails | ValidationProblemDetails,
  { boardId: string; body: CreateColumnBody }
> =>
  useMutation({
    mutationFn: async ({ boardId, body }) => {
      const response = await api.columns.createColumn(boardId, body)
      if (!response.ok) throw response.error
      return response.data
    },
  })
