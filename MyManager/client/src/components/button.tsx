import React from "react"

type ButtonVariant = "text" | "filled" | "outlined"

interface ButtonProperties extends React.ButtonHTMLAttributes<HTMLButtonElement> {
    variant?: ButtonVariant
    isLoading?: boolean
}

const Button: React.FC<ButtonProperties> = ({
                                                variant = "outlined",
                                                onClick,
                                                disabled,
                                                children,
                                                ...rest
                                            }) => (
    <button className={"button"} onClick={onClick} disabled={disabled} {...rest}>
        {children}
    </button>
)

export default Button
