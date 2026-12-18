import type { DialogHTMLAttributes } from "react"

type DialogProperties = DialogHTMLAttributes<HTMLDialogElement> & {
  children: React.ReactNode
}

export const Dialog: React.FC<DialogProperties> = ({ children, ...props }: DialogProperties) => {
  return <dialog {...props}>{children}</dialog>
}
