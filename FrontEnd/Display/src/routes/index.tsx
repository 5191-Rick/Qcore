import { RouteObject, Navigate } from "react-router-dom";
import DisplaySignin from "../pages/Display/DisplayHome";
import DisplayLayout from "../layouts/DisplayLayout";
import DisplayTv from "../pages/Display/DisplayTv";
import DisplayTvWithVideo from "../pages/Display/DisplayWithVideo";

const routes: RouteObject[] = [
    { path: '/DisplayHome', element: <DisplaySignin /> },
    { path: '/', element: <Navigate to="/DisplayHome" /> },
    {
        path: "/display",
        element: <DisplayLayout />,
        children: [
            { index: true, element: <DisplayTv /> } //Switch to "DisplayTv" for no video mode
        ]
    },
    {
        path: "/video",
        element: <DisplayLayout />,
        children: [
            { index: true, element: <DisplayTvWithVideo /> } //Switch to "DisplayTv" for no video mode
        ]
    },
];

export default routes;      