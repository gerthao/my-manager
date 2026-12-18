import {
    createContext,
    useRef,
    useContext,
    useState,
    type ReactNode,
    type ButtonHTMLAttributes,
    type HtmlHTMLAttributes,
    type FC,
    type AnchorHTMLAttributes,
} from "react"
import {useClickOutside} from "../hooks/useClickOutside"
import {ArrowUp} from "iconoir-react"

type DropdownContextProperties = {
    open: boolean
    toggle: () => void
}
// Context so the trigger can toggle state without prop-drilling
const DropdownContext = createContext<DropdownContextProperties>({
    open: false,
    toggle: () => {
    },
})

type DropdownProperties = HtmlHTMLAttributes<HTMLDivElement> & {
    children: ReactNode
}

export const Dropdown: FC<DropdownProperties> = ({children, ...props}) => {
    const [open, setOpen] = useState(false)
    const ref = useRef<HTMLDivElement>(null)

    useClickOutside(ref, () => setOpen(false), open)

    const toggle = () => setOpen((isOpen) => !isOpen)

    return (
        <DropdownContext.Provider value={{open, toggle}}>
            <div ref={ref} className="dropdown" {...props}>
                {children}
            </div>
        </DropdownContext.Provider>
    )
}

type DropdownTriggerProperties = ButtonHTMLAttributes<HTMLButtonElement> & {
    children: ReactNode
}

export const DropdownTrigger: FC<DropdownTriggerProperties> = ({children, ...props}) => {
    const {open, toggle} = useContext(DropdownContext)
    return (
        <button
            type="button"
            className="dropdown-trigger"
            onClick={toggle}
            aria-expanded={open}
            aria-haspopup="listbox"
            {...props}
        >
            {children}
            <ArrowUp className="dropdown-trigger-icon" aria-hidden={true}></ArrowUp>
        </button>
    )
}

type DropdownMenuProperties = HtmlHTMLAttributes<HTMLUListElement> & {
    children: ReactNode
}

export const DropdownMenu: FC<DropdownMenuProperties> = ({children, ...props}) => {
    const {open} = useContext(DropdownContext)
    return (
        <ul role="listbox" aria-hidden={open} className="dropdown-menu" {...props}>
            {children}
        </ul>
    )
}

type DropdownMenuItemComponentProps = AnchorHTMLAttributes<HTMLAnchorElement> & {
    href?: string
    children: ReactNode
}

export const DropdownMenuItem: FC<DropdownMenuItemComponentProps> = ({
                                                                         href,
                                                                         children,
                                                                         ...props
                                                                     }) => (
    <li className="dropdown-menu-item">
        <a className="dropdown-menu-item-action" href={href ?? "#"} {...props}>
            {children}
        </a>
    </li>
)
