import {createContext} from "react"

const AlertContext = createContext()

type AlertLevel = "success" | "info" | "warning" | "error"

export const AlertProvider = ({children}: { children: React.ReactNode }) => {
    const [alert, setAlert] = useState(null)
    const showAlert = (message: string, level: AlertLevel = "info") => setAlert({message, level})
    const hideAlert = () => setAlert(null)

    return (
        <AlertContext.Provider value={{showAlert, hideAlert}}>
            {children}
            {alert && <Alert level={alert.level}>{alert.message}</Alert>}
        </AlertContext.Provider>
    )
}

type AlertProperties = React.HtmlHTMLAttributes<HTMLDivElement> & {
    icon?: React.ReactNode
    children: React.ReactNode
    level: AlertLevel
    closable: boolean
    autoHide: boolean
}

export const AlertTitle = ({children}: { children: React.ReactNode }) => {
    return <h2 className="alert-title">{children}</h2>
}

export const Alert: React.FC<AlertProperties> = ({
                                                     icon,
                                                     children,
                                                     level = "info",
                                                     closable = false,
                                                     autoHide = false,
                                                     ...props
                                                 }) => {
    return (
        <div className="alert" data-alert-level={level} role="alert">
            <div className="alert-icon">{icon}</div>
            <div className="alert-message">{children}</div>
        </div>
    )
}
