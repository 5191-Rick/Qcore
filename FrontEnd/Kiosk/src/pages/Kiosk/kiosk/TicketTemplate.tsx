import { forwardRef } from "react";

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
        style={{
          width: "280px", //80mm
          fontFamily: "monospace",
          padding: "10px",
          textAlign: "center",
          color: "#000",
          backgroundColor: "#fff",
        }}
      >
        {/* Header */}
        <div style={{ fontSize: "16px", fontWeight: "bold" }}>
          Q Core System
        </div>

        <div style={{ fontSize: "12px", marginBottom: "6px" }}>
          Queue Ticket
        </div>

        <div style={{ borderTop: "1px dashed black", margin: "6px 0" }} />

        {/* Service */}
        <div style={{ fontSize: "14px", marginBottom: "4px" }}>
          {serviceName}
        </div>

        {/* Queue Number */}
        <div
          style={{
            fontSize: "48px", // bigger font.
            fontWeight: "bold",
            margin: "12px 0",
            letterSpacing: "2px",
          }}
        >
          {queueNumber}
        </div>

        <div style={{ borderTop: "1px dashed black", margin: "6px 0" }} />

        {/* Time */}
        <div style={{ fontSize: "12px", marginBottom: "4px" }}>
          {registeredAt}
        </div>

        {/* Message */}
        <div style={{ fontSize: "12px", marginTop: "6px" }}>
          Please wait for your number
        </div>

        <div style={{ fontSize: "12px" }}>Thank you</div>

        {/* Cut space */}
        <div style={{ height: "30px" }} />
      </div>
    );
  }
);

export default TicketTemplate;