import { RouteObject, Navigate } from "react-router";
import { queues } from "./queues";
//import AuthPage from '../pages/AuthPage';
import LoginPage from "../pages/LoginPage";

const routes: RouteObject[] = [
    { path: '/Login', element: <LoginPage /> },
    { path: '/', element: <Navigate to="/Login" /> },
    ...queues
];

export default routes;
