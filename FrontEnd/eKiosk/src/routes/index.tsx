    import { RouteObject, Navigate } from "react-router";
    import { queues } from "./queues";
    import EKioskSignIn from "../pages/Kiosk/e-kiosk/components/eKioskSignIn";

    const routes: RouteObject[] = [
        { path: '/EkioskTablet', element: <EKioskSignIn/> },
        { path: '*', element: <Navigate to="/EkioskTablet" /> },
        ...queues
    ];

    export default routes;      