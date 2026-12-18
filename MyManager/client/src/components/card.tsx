import {type ReactNode} from "react"

export const CardTitle = ({children}: { children?: ReactNode }) => (
    <h3 className="card-title">{children}</h3>
)

export const CardBody = ({children}: { children?: ReactNode }) => (
    <div className="card-body">{children}</div>
)

export const CardContent = ({children}: { children?: ReactNode }) => (
    <p className="card-content">{children}</p>
)

export const CardActions = ({children}: { children?: ReactNode }) => (
    <div className="card-actions">{children}</div>
)

export const CardImage = ({children}: { children?: ReactNode }) => (
    <div className="card-image">{children}</div>
)

export const CardLink = ({href, children}: { href: string; children?: ReactNode }) => (
    <a className="card-link" href={href}>
        {children}
    </a>
)

export const Card = ({
                         children,
                         size,
                         style,
                     }: {
    children?: ReactNode
    size?: string
    style?: React.CSSProperties
}) => {
    const styles: Record<string, unknown> = {}

    if (size) {
        styles["width"] = size
    }

    return (
        <div className={"card"} style={{...styles, ...style}}>
            {children}
        </div>
    )
}
