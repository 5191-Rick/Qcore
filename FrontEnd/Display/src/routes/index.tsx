import { RouteObject, Navigate } from "react-router-dom";
import DisplaySignin from "../pages/Display/DisplayHome";
import DisplayLayout from "../layouts/DisplayLayout";
import DisplayTvWithVideo from "../pages/Display/DisplayWithVideo";

const routes: RouteObject[] = [
    { path: '/DisplayHome', element: <DisplaySignin /> },
    { path: '/', element: <Navigate to="/DisplayHome" /> },
    {
        path: "/display",
        element: <DisplayLayout />,
        children: [
            { index: true, element: <DisplayTvWithVideo /> } //Switch to "DisplayTv" for no video mode
        ]
    },
];

export default routes;      