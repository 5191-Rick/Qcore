import { RouteObject, Navigate } from "react-router";
import { queues } from "./queues";
import AppointmentLandingPage from "../pages/Appointment/pages/AppointmentLandingPage";

    const routes: RouteObject[] = [
        { path: '/Appointment', element: <AppointmentLandingPage/> },
        { path: '*', element: <Navigate to="/Appointment" /> },
        ...queues
    ];

    export default routes;      