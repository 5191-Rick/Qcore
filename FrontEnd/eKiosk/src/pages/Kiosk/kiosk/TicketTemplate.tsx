import  { forwardRef } from "react";

interface TicketTemplateProps {
  serviceName: string;
  queueNumber: string;
  registeredAt: string; 
}

const TicketTemplate = forwardRef<HTMLDivElement, TicketTemplateProps>(
  ({ serviceName, queueNumber, registeredAt }, ref) => {
    return (
      <div
        ref={ref}
        className="w-64 p-4 border border-black bg-white text-center font-mono"
      >
        <h2 className="text-lg font-bold mb-2">{serviceName}</h2>
        <p className="text-3xl font-extrabold mb-2">{queueNumber}</p>
        <p className="text-sm text-gray-700">{registeredAt}</p>

      </div>
    );
  }
);

export default TicketTemplate;
