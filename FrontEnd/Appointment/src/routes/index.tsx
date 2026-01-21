import { RouteObject, Navigate } from "react-router";
import { appointments } from "./appointments";
import AppointmentLandingPage from "../pages/Appointment/pages/AppointmentLandingPage";

    const routes: RouteObject[] = [
        { path: '*', element: <Navigate to="/Appointment" /> },
        ...appointments
    ];

    export default routes;      