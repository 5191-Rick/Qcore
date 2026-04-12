    import { RouteObject, Navigate } from "react-router";
    import { queues } from "./queues";

    const routes: RouteObject[] = [
        ...queues,
        { path: "*", element: <Navigate to="/" /> },
    ];

    export default routes;      