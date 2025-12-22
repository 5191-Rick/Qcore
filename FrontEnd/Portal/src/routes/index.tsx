import { RouteObject, Navigate } from "react-router";
import { queues } from "./queues";
import AuthPage from '../pages/AuthPage';

const routes: RouteObject[] = [
    { path: '/Login', element: <AuthPage /> },
    { path: '/', element: <Navigate to="/Login" /> },
    ...queues
];

export default routes;
