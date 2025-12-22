    import { RouteObject, Navigate } from "react-router-dom";
    import { queues } from "./queues";
    import DisplaySignin from "../pages/Display/DisplayHome";

    const routes: RouteObject[] = [
        { path: '/DisplayHome', element: <DisplaySignin /> },
        { path: '/', element: <Navigate to="/DisplayHome" /> },
        ...queues
    ];

    export default routes;      