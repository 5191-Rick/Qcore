import { RouteObject, Navigate } from "react-router";
import KioskSignIn from "../pages/Kiosk/kiosk/KioskSignIn";
import KioskHome from "../pages/Kiosk/kiosk/KioskHome";
import CreateQueuePage from "../pages/Kiosk/kiosk/CreateQueuePage";
import WalkInService from "../pages/Kiosk/kiosk/WalkInService";

const routes: RouteObject[] = [
    { path: "*", element: <Navigate to="/" /> },
    { path: "/", 
        element: <KioskSignIn /> 
    },
    {
        path: "/kioskhome",
        element: <KioskHome />,   //
    },
    {
        path: "/walkinservice",
        element: <WalkInService />,   //
    },
    {
        path: "/create",
        element: <CreateQueuePage />,
    },
];

    export default routes;      