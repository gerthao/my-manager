// formContext.ts
// import { createFormHookContexts, formOptions, useForm } from "@tanstack/react-form"
// export const { fieldContext, formContext, useFieldContext } = createFormHookContexts()

// useAppForm.ts
// import { createFormHook } from "@tanstack/react-form"
import { isValidationProblem } from "../../../common/functions.ts"
import { useNavigate } from "@tanstack/react-router"
import { useQueryClient } from "@tanstack/react-query"
import { useCreateBoardMutation } from "../../../mutations/project-board/mutations.ts"
import { Route } from "../../../routes/project-board/boards.new.tsx"
import { Form, FormGroup } from "../../../components/form.tsx"
import { formOptions, useForm } from "@tanstack/react-form"
import React from "react"

// export const { useAppForm } = createFormHook({
//   fieldContext,
//   formContext,
//   fieldComponents: {}, // register reusable inputs here
//   formComponents: {},
// })

interface CreateBoard {
  name: string
  description: string | null
}

// Component usage
export function CreateBoardForm(): React.JSX.Element {
  const { projectBoardApi } = Route.useRouteContext()
  const navigate = useNavigate()
  const queryClient = useQueryClient()
  const createBoard = useCreateBoardMutation(projectBoardApi)

  const defaultCreateBoard: CreateBoard = {
    name: "",
    description: null,
  }

  const formOpts = formOptions({
    defaultValues: defaultCreateBoard,
  })

  const form = useForm({
    ...formOpts,
    onSubmit: async ({ value, formApi }) => {
      createBoard.mutate(value, {
        onError: (problem) => {
          // TODO: Render the errors on the form
          if (isValidationProblem(problem) && problem.errors) formApi.setErrorMap(problem.errors)
          // TODO: Eventually replace with an alert/toast component
          else alert(problem.title)

          // formAPi.reset seems to allow the form to be submitted again after error
          formApi.reset({ ...value })
        },
        onSuccess: (createBoardResponse) => {
          void queryClient.invalidateQueries({
            queryKey: ["boards"],
            exact: true,
          })
          window.alert("Board created!")
          formApi.reset()

          navigate({
            to: `/project-board/boards/$boardId/$slug`,
            params: {
              boardId: createBoardResponse.boardId.toString(),
              slug: createBoardResponse.slug,
            },
          })
        },
      })
    },
  })

  return (
    <Form
      className="form"
      style={{
        "--grid-template-columns": "1fr",
        "--gap": "1rem",
      }}
      onSubmit={(e) => {
        e.preventDefault()
        e.stopPropagation()
        void form.handleSubmit()
      }}
    >
      <form.Field name="name">
        {(field) => (
          <FormGroup>
            <label htmlFor={field.name}>{field.name}</label>
            <input
              id={field.name}
              name={field.name}
              onChange={(e) => field.handleChange(e.target.value)}
              required
              aria-required={"true"}
              autoComplete={"false"}
              autoCapitalize={"true"}
              autoFocus={true}
              placeholder="Enter name"
            />
          </FormGroup>
        )}
      </form.Field>
      <form.Field name="description">
        {(field) => (
          <FormGroup>
            <label htmlFor={field.name}>
              {field.name} <span>(Optional)</span>
            </label>
            <textarea
              id={field.name}
              name={field.name}
              onChange={(e) => field.handleChange(e.target.value)}
              placeholder="Enter description"
            />
          </FormGroup>
        )}
      </form.Field>
      <button className={"button"} data-variant="filled" type="submit">
        Submit
      </button>
    </Form>
  )
}
