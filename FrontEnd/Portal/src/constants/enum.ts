
export enum QUEUE_STATUS_ENUM {
    WAITING = 1,
    SERVING,
    ENDED,
    MISSED,
    STORED,

    FINAL // Always place this at the end, not an actual status
}