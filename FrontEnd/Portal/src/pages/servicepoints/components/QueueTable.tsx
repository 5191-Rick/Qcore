import React from 'react';
import { QueuesPerPageSOT } from '../../../constants/pagination';
import { QueueItem } from '../../../types/Queue';
import { useWaitTime } from '../customHook/useTimeDisplay';
import { QUEUE_STATUS_ENUM } from '../../../constants/enum';

interface QueueTableProps {
  queues: QueueItem[];
  selectedQueue: QueueItem | null;
  onQueueSelect: (queue: QueueItem) => void;
  currentPage: number;
  onPageChange: (page: number) => void;
  queuesPerPage?: number;
  tableType: 'missed' | 'stored' | 'waiting' | 'ended';
  timeField: 'createTime' | 'endTime';
}

// Time Display Components
const WaitingTimeDisplay: React.FC<{ createTime: string }> = ({ createTime }) => {
  const waitingTime = useWaitTime(createTime);
  return <span>{waitingTime}</span>;
};

// Simple component to display endTime for stored/missed/ended tables
const EndTimeDisplay: React.FC<{ endTime: string }> = ({ endTime }) => {
  if (!endTime) return <span>-</span>;
  
  return (
    <span>
      {new Date(endTime).toLocaleTimeString([], {
        hour: '2-digit',
        minute: '2-digit',
        hour12: true,
      })}
    </span>
  );
};

const QueueTable: React.FC<QueueTableProps> = ({
  queues,
  selectedQueue,
  onQueueSelect,
  currentPage,
  onPageChange,
  queuesPerPage = QueuesPerPageSOT,
  tableType,
  timeField,
}) => {

  const totalPages = Math.max(1, Math.ceil(queues.length / queuesPerPage));
  const pagedQueues = queues.slice(
    (currentPage - 1) * queuesPerPage,
    currentPage * queuesPerPage
  );

  const getStatusConfig = () => {
    if (tableType === 'missed') {
      return {
        status: 'Missed',
        statusColor: 'text-red-600 font-medium',
        selectedBg: 'border-3 border-black font-semibold',
        timeLabel: 'Missed Time',
        emptyMessage: 'No missed queues at the moment.',
        countLabel: 'missed queues'
      };
    } else if (tableType === 'stored') {
      return {
        status: 'Stored',
        statusColor: 'text-gray-600 font-medium',
        selectedBg: 'border-3 border-black font-semibold',
        timeLabel: 'Stored Time',
        emptyMessage: 'No stored queues at the moment.',
        countLabel: 'stored queues'
      };
    } else if (tableType === 'ended') {
      return {
        status: 'Ended',
        statusColor: 'text-green-600 font-medium',
        selectedBg: 'border-3 border-black font-semibold',
        timeLabel: 'Ended Time',
        emptyMessage: 'No ended queues at the moment.',
        countLabel: 'ended queues'
      };
    } else {
      return {
        status: 'Waiting',
        statusColor: 'text-blue-600 font-medium',
        selectedBg: 'border-3 border-black font-semibold',
        timeLabel: 'Waiting Time',
        emptyMessage: 'No waiting queues at the moment.',
        countLabel: 'active queues'
      };
    }
  };

  const config = getStatusConfig();

  return (
    <div className="flex-1 bg-white rounded-lg border border-gray-200">
      {/* Table Header */}
      <div className="border-b border-gray-200 p-4">
        <div className="grid grid-cols-5 gap-4">
          <div className="font-semibold text-gray-900">Queue No.</div>
          <div className="font-semibold text-gray-900">Reg Time</div>
          <div className="font-semibold text-gray-900">{config.timeLabel}</div>
          <div className="font-semibold text-gray-900">Service</div>
          <div className="font-semibold text-gray-900">Status</div>
        </div>
      </div>

      {/* Table Content */}
      <div className="p-4">
        {pagedQueues.length === 0 ? (
          <div className="text-center py-8 text-gray-500">
            {config.emptyMessage}
          </div>
        ) : (
          <div className="space-y-2">
            {pagedQueues.map((q) => {
              const isServing =
                tableType === 'waiting' &&
                q.statusId === QUEUE_STATUS_ENUM.SERVING;
              const isSelected = selectedQueue?.guid === q.guid;
              let className = 'grid grid-cols-5 gap-4 p-3 rounded-md cursor-pointer transition-colors ';
              
              if (isServing && isSelected) {
                className += 'bg-green-100 border-3 border-black font-semibold';
              } else if (isServing) {
                className += 'bg-green-100 border border-green-300 font-semibold';
              } else if (isSelected) {
              
                className += `${config.selectedBg} border font-semibold`;
              } else {
                className += 'bg-gray-50 hover:bg-gray-100 border border-transparent';
              }
              
              return (
                <div
                  key={q.guid}
                  className={className}
                  onClick={() => onQueueSelect(q)}
                >
                <div className="font-medium">{q.queueNumber}</div>
                <div className="text-gray-600">
                  {new Date(q.createTime).toLocaleTimeString([], {
                    hour: '2-digit',  
                    minute: '2-digit',
                    hour12: true,
                  })}
                </div>
                {/* Time Display - Different logic based on table type */}
                <div className="text-gray-600">
                  {tableType === 'waiting' ? (
                    <WaitingTimeDisplay createTime={q[timeField]} />
                  ) : (
                    <EndTimeDisplay endTime={q.endTime} />
                  )}
                </div>
                <div className="text-gray-600">{q.service?.name ?? '-'}</div>
                <div className={
                  tableType === 'waiting' 
                    ? (q.statusId === QUEUE_STATUS_ENUM.SERVING ? 'text-gray-600 font-medium' : 'text-gray-600 font-medium')
                    : config.statusColor
                }>
                  {tableType === 'waiting' 
                    ? (q.statusId === QUEUE_STATUS_ENUM.SERVING ? 'Serving' : q.statusId === QUEUE_STATUS_ENUM.WAITING ? 'Waiting' : 'Other')
                    : config.status
                  }
                </div>
              </div>
              );
            })}
          </div>
        )}
      </div>

      {/* Pagination Footer */}
      <div className="border-t border-gray-200 px-4 py-3 flex justify-between items-center">
        <p className="text-gray-600">
          Page {currentPage} of {totalPages} • {queues.length} {config.countLabel}
        </p>
        <div className="flex gap-2 items-center">
          <button
            disabled={currentPage === 1}
            onClick={() => onPageChange(1)}
            className="px-3 py-1 bg-gray-300 text-black rounded disabled:opacity-50 disabled:cursor-not-allowed hover:bg-gray-400 transition-colors cursor-pointer"
          >
            First
          </button>
          <button
            disabled={currentPage === 1}
            onClick={() => onPageChange(Math.max(1, currentPage - 1))}
            className="px-3 py-1 bg-gray-300 text-black rounded disabled:opacity-50 disabled:cursor-not-allowed hover:bg-gray-400 transition-colors cursor-pointer"
          >
            Previous
          </button>
          <button
            disabled={currentPage === totalPages}
            onClick={() => onPageChange(Math.min(currentPage + 1, totalPages))}
            className="px-3 py-1 bg-gray-300 text-black rounded disabled:opacity-50 disabled:cursor-not-allowed hover:bg-gray-400 transition-colors cursor-pointer"
          >
            Next
          </button>
          <button
            disabled={currentPage === totalPages}
            onClick={() => onPageChange(totalPages)}
            className="px-3 py-1 bg-gray-300 text-black rounded disabled:opacity-50 disabled:cursor-not-allowed hover:bg-gray-400 transition-colors cursor-pointer"
          >
            Last
          </button>
        </div>
      </div>
    </div>
  );
};

export default QueueTable;