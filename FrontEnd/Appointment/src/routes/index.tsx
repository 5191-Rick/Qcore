import { RouteObject, Navigate } from "react-router";
import { appointments } from "./appointments";

    const routes: RouteObject[] = [
        { path: '*', element: <Navigate to="/Appointment" /> },
        ...appointments
    ];

    export default routes;      