import React, { useEffect, useState } from "react";
import { useQuery, useQueryClient, useMutation } from "@tanstack/react-query";
import { useForm, useFormState } from "react-hook-form";
import {
  fetchQueuesApi,
  fetchStoredQueueListApi,
  fetchMissQueueApi,
  fetchEndedQueueApi,
  EditRemarkApi,
} from "../../api/queueApi";
import { QueueItem } from "../../types/Queue";
import { QueuesPerPageSOT } from "../../constants/pagination";

import {
  callNextQueue,
  endQueue,
  callSelectedQueue,
  missQueue,
  storeQueue,
} from "./services/CoreServices";
import TransferQueue from "./services/TransferQueue";
import { useDisplaySignalR } from "../../context/SignalRContextDisplay";
import { useKioskSignalR } from "../../context/SignalRContextKiosk";
import UserMenu from "./components/UserMenu";
import ActionSidebar from "./components/ActionSidebar";
import QueueTable from "./components/QueueTable";
import { useSidebarItems } from "./customHook/useSidebarItems";
import { useUserContext } from "../hooks/useUserContext";

import "primereact/resources/themes/lara-light-blue/theme.css";
import "../../index.css";
import { toast } from "react-toastify";
import { QUEUE_STATUS_ENUM } from "../../constants/enum";

// Form types for different actions
type QueueActionFormData = {
  selectedQueueGuid?: string;
  actionType:
    | "callNext"
    | "callSelected"
    | "endQueue"
    | "storeQueue"
    | "missQueue"
    | "transfer";
};

const ServicePoint2: React.FC = () => {
  const queryClient = useQueryClient();
  const { displayHub, isConnected: isDisplayConnected } = useDisplaySignalR();
  const { kioskHub, isConnected: isKioskConnected } = useKioskSignalR();
  const { username } = useUserContext();
  const [selectedQueue, setSelectedQueue] = useState<QueueItem | null>(null);
  const [showTransferModal, setShowTransferModal] = useState(false);
  const [currentPage, setCurrentPage] = useState(1);
  const [activeTab] = useState("Active");
  const [showUserDropdown, setShowUserDropdown] = useState(false);
  const [remarks, setRemarks] = useState("");

  const queuesPerPage = QueuesPerPageSOT;
  const guid = localStorage.getItem("selectedModuleGuid");

  // Initialize form for queue actions
  const queueActionForm = useForm<QueueActionFormData>({
    defaultValues: {
      selectedQueueGuid: undefined,
      actionType: "callNext",
    },
    mode: "onChange",
  });

  const { isSubmitting } = useFormState({ control: queueActionForm.control });

  const { data: queues = [], isFetching: isFetchingQueues } = useQuery<
    QueueItem[],
    Error
  >({
    queryKey: ["queues", guid],
    queryFn: () => fetchQueuesApi(guid!),
    enabled: !!guid,
    refetchOnWindowFocus: false,
    refetchOnMount: true,
    refetchOnReconnect: true,
    retry: true,
  });

  const { data: storedQueues = [] } = useQuery<QueueItem[], Error>({
    queryKey: ["storedQueues", guid],
    queryFn: () => fetchStoredQueueListApi(guid!),
    enabled: !!guid,
    refetchOnWindowFocus: false,
    refetchOnMount: true,
    refetchOnReconnect: true,
    retry: true,
  });

  const { data: missQueues = [] } = useQuery<QueueItem[], Error>({
    queryKey: ["missQueues", guid],
    queryFn: () => fetchMissQueueApi(guid!),
    enabled: !!guid,
    refetchOnWindowFocus: false,
    refetchOnMount: true,
    refetchOnReconnect: true,
    retry: true,
  });

  const { data: endedQueues = [] } = useQuery<QueueItem[], Error>({
    queryKey: ["endedQueues", guid],
    queryFn: () => fetchEndedQueueApi(guid!),
    enabled: !!guid,
    refetchOnWindowFocus: false,
    refetchOnMount: true,
    refetchOnReconnect: true,
    retry: true,
  });

  // Unified mutation for all queue actions
  const queueActionMutation = useMutation({
    mutationFn: async (data: QueueActionFormData) => {
      if (!guid) {
        throw new Error("ServicePoint GUID is missing");
      }

      switch (data.actionType) {
        case "callNext":
          return callNextQueue(guid);
        case "callSelected":
          if (!data.selectedQueueGuid) {
            throw new Error("No queue selected for calling");
          }
          return callSelectedQueue(guid, data.selectedQueueGuid);
        case "endQueue":
          return endQueue(guid);
        case "storeQueue":
          return storeQueue(guid);
        case "missQueue":
          return missQueue(guid);
        default:
          throw new Error(`Unknown action type: ${data.actionType}`);
      }
    },

    onSuccess: (_, variables) => {
      console.log(`${variables.actionType} executed successfully!`);

      // Clear selected queue BEFORE resetting form for actions that should clear selection
      if (
        ["callSelected", "callNext", "endQueue"].includes(variables.actionType)
      ) {
        setSelectedQueue(null);
      }

      // Reset form state after clearing selection
      queueActionForm.reset({
        selectedQueueGuid: undefined,
        actionType: "callNext",
      });
    },
    onError: (error, variables) => {
      console.error(`Failed to execute ${variables.actionType}:`, error);

      // Set form error
      queueActionForm.setError("root", {
        type: "manual",
        message: `Failed to ${variables.actionType.replace(/([A-Z])/g, " $1").toLowerCase()}`,
      });
    },
  });

  const editRemarksMutation = useMutation({
    mutationFn: async () => {
      if (!guid) {
        throw new Error("ServicePoint GUID is missing");
      }
      if (!selectedQueue?.guid) {
        throw new Error("No Queue selected");
      }

      return EditRemarkApi(guid, selectedQueue.guid, remarks);
    },
    onSuccess: (data) => {
      console.log("Remarks updated successfully!");
      toast.success(`Queue ${data.queueNumber} remarks updated`, {
        autoClose: 2000,
      });

      queryClient.invalidateQueries({ queryKey: ["queues", guid] });
    },
    onError: (error) => {
      console.error("Failed to update remarks:", error);
      toast.error("Failed to update remarks");
    },
  });

  const handleEditRemarks = () => {
    if (!selectedQueue?.guid) {
      alert("Please select a queue first");
      return;
    }
    editRemarksMutation.mutate();
  };

  // Helper function to execute queue actions
  const executeQueueAction = (
    actionType: QueueActionFormData["actionType"],
    selectedQueueGuid?: string,
  ) => {
    // For callSelected, ensure we have a valid selection
    if (actionType === "callSelected") {
      if (!selectedQueue || !selectedQueue.guid) {
        console.error("No queue selected for calling");
        return;
      }
      selectedQueueGuid = selectedQueue.guid;
    }

    const formData: QueueActionFormData = {
      actionType,
      selectedQueueGuid,
    };

    queueActionForm.handleSubmit(() => {
      queueActionMutation.mutate(formData);
    })();
  };

  // Check if all critical connections/data are ready

  // Computed values for button states
  const existingServingQueue = queues.find((q) => q.statusId === QUEUE_STATUS_ENUM.SERVING);
  const waitingQueues = queues.filter(
    (q) => q.statusId === QUEUE_STATUS_ENUM.WAITING && q.guid !== existingServingQueue?.guid,
  );
  const isQueriesLoading = isFetchingQueues;
  const isAnyActionInProgress = isSubmitting || queueActionMutation.isPending;
  const isRefreshing = isFetchingQueues;
  const isSignalRReady = isDisplayConnected && isKioskConnected;
  const isAppReady = isSignalRReady && isQueriesLoading;

  const isSelectedQueueServing = () => {
    return selectedQueue?.statusId === QUEUE_STATUS_ENUM.SERVING;
  };

  // Button state helpers
  const getButtonState = (
    actionType: string,
    additionalCondition: boolean = true,
  ) => {
    const isCurrentAction =
      queueActionMutation.variables?.actionType === actionType;
    const isMutationLoading = isCurrentAction && queueActionMutation.isPending;
    const isLoading = isMutationLoading || isQueriesLoading || !isSignalRReady;

    // Special handling for callSelected action
    let isDisabled;
    if (actionType === "callSelected") {
      isDisabled = !selectedQueue || isAnyActionInProgress || isRefreshing;
    } else if (["storeQueue", "endQueue", "missQueue"].includes(actionType)) {
      isDisabled =
        !additionalCondition || isAnyActionInProgress || isRefreshing;
    } else {
      isDisabled =
        !additionalCondition || isAnyActionInProgress || isRefreshing;
    }

    return { isLoading, isDisabled };
  };

  const getFilteredQueues = () => {
    switch (activeTab) {
      case "Active":
        { const existingServingQueue = queues.find((q) => q.statusId === QUEUE_STATUS_ENUM.SERVING);
        const waitingQueues = queues.filter(
          (q) => q.statusId === QUEUE_STATUS_ENUM.WAITING && q.guid !== existingServingQueue?.guid,
        );
        return [existingServingQueue, ...waitingQueues].filter(
          Boolean,
        ) as QueueItem[]; }
      case "Missed":
        return missQueues;
      case "Stored":
        return storedQueues;
      case "Ended":
        return endedQueues;
      default:
        return queues;
    }
  };

  // Check if call button should be enabled
  const canCallSelectedQueue = () => {
    return (
      selectedQueue !== null &&
      !isAnyActionInProgress &&
      !isRefreshing &&
      queues.some((q) => q.guid === selectedQueue?.guid)
    ); // Ensure queue still exists and is waiting
  };

  const displayQueues = getFilteredQueues();

  // Time calculation function for QueueTable

  // Invalidation functions
  const invalidateActiveQueues = React.useCallback(
    (source: string, action: string, queueNumber?: string) => {
      console.log(
        `${source} - ${action}${queueNumber ? `: ${queueNumber}` : ""} - Invalidating active queues`,
      );
      queryClient.invalidateQueries({ queryKey: ["queues", guid] });
    },
    [queryClient, guid],
  );

  const invalidateStoredQueues = React.useCallback(
    (source: string, action: string, queueNumber?: string) => {
      console.log(
        `${source} - ${action}${queueNumber ? `: ${queueNumber}` : ""} - Invalidating stored queues`,
      );
      queryClient.invalidateQueries({ queryKey: ["storedQueues", guid] });
    },
    [queryClient, guid],
  );

  const invalidateMissedQueues = React.useCallback(
    (source: string, action: string, queueNumber?: string) => {
      console.log(
        `${source} - ${action}${queueNumber ? `: ${queueNumber}` : ""} - Invalidating missed queues`,
      );
      queryClient.invalidateQueries({ queryKey: ["missQueues", guid] });
    },
    [queryClient, guid],
  );

  const invalidateEndedQueues = React.useCallback(
    (source: string, action: string, queueNumber?: string) => {
      console.log(
        `${source} - ${action}${queueNumber ? `: ${queueNumber}` : ""} - Invalidating ended queues`,
      );
      queryClient.invalidateQueries({ queryKey: ["endedQueues", guid] });
    },
    [queryClient, guid],
  );

  const invalidateAllQueues = React.useCallback(
    (source: string, action: string, queueNumber?: string) => {
      console.log(
        `${source} - ${action}${queueNumber ? `: ${queueNumber}` : ""} - Invalidating all queues`,
      );
      queryClient.invalidateQueries({ queryKey: ["queues", guid] });
      queryClient.invalidateQueries({ queryKey: ["storedQueues", guid] });
      queryClient.invalidateQueries({ queryKey: ["missQueues", guid] });
      queryClient.invalidateQueries({ queryKey: ["endedQueues", guid] });
    },
    [queryClient, guid],
  );

  useEffect(() => {
    if (!displayHub || !guid) return;

    const handleQueueCreated = (queueNumber: string) => {
      invalidateActiveQueues("Display", "Queue created", queueNumber);
    };

    const handleQueueStatusChanged = (queueNumber: string) => {
      invalidateActiveQueues("Display", "Status changed", queueNumber);
      invalidateEndedQueues("Display", "Status changed", queueNumber);
    };

    const handleQueueEnded = (queueNumber: string) => {
      invalidateActiveQueues("Display", "Queue ended", queueNumber);
      invalidateEndedQueues("Display", "Queue ended", queueNumber);
    };

    const handleQueueMissed = (queueNumber: string) => {
      invalidateActiveQueues("Display", "Queue missed", queueNumber);
      invalidateMissedQueues("Display", "Queue missed", queueNumber);
    };

    const handleQueueTransferred = (queueNumber: string) => {
      invalidateActiveQueues("Display", "Queue transferred", queueNumber);
    };

    const handleQueueStored = (queueNumber: string) => {
      invalidateActiveQueues("Display", "Queue stored", queueNumber);
      invalidateStoredQueues("Display", "Queue stored", queueNumber);
    };

    const handleQueueReactivated = (queueNumber: string) => {
      invalidateAllQueues("Display", "Queue reactivated", queueNumber);
    };

    const handleServiceWaitingNumChanged = (
      serviceGuid: string,
      waitingCount: number,
    ) => {
      invalidateActiveQueues(
        "Display",
        `Service ${serviceGuid} waiting count: ${waitingCount}`,
      );
    };

    displayHub.on("QueueCreated", handleQueueCreated);
    displayHub.on("QueueStatusChanged", handleQueueStatusChanged);
    displayHub.on("QueueEnded", handleQueueEnded);
    displayHub.on("QueueMissed", handleQueueMissed);
    displayHub.on("QueueTransferred", handleQueueTransferred);
    displayHub.on("QueueStored", handleQueueStored);
    displayHub.on("QueueReactivated", handleQueueReactivated);
    displayHub.on("ServiceWaitingNumChanged", handleServiceWaitingNumChanged);

    return () => {
      displayHub.off("QueueCreated", handleQueueCreated);
      displayHub.off("QueueStatusChanged", handleQueueStatusChanged);
      displayHub.off("QueueEnded", handleQueueEnded);
      displayHub.off("QueueMissed", handleQueueMissed);
      displayHub.off("QueueTransferred", handleQueueTransferred);
      displayHub.off("QueueStored", handleQueueStored);
      displayHub.off("QueueReactivated", handleQueueReactivated);
      displayHub.off(
        "ServiceWaitingNumChanged",
        handleServiceWaitingNumChanged,
      );
    };
  }, [
    displayHub,
    guid,
    invalidateActiveQueues,
    invalidateStoredQueues,
    invalidateMissedQueues,
    invalidateAllQueues,
    invalidateEndedQueues,
  ]);

  useEffect(() => {
    if (!kioskHub) return;

    const handleServiceWaitingNumChanged = (
      serviceGuid: string,
      waitingCount: number,
    ) => {
      queryClient.invalidateQueries({ queryKey: ["queues", guid] });
      console.log(
        `Kiosk - Service ${serviceGuid} waiting count: ${waitingCount}`,
      );
    };

    const handleQueueCreated = (queueNumber: string, serviceGuid: string) => {
      queryClient.invalidateQueries({ queryKey: ["queues", guid] });
      console.log(
        `Kiosk created queue ${queueNumber} for service ${serviceGuid}`,
      );
    };

    kioskHub.on("ServiceWaitingNumChanged", handleServiceWaitingNumChanged);
    kioskHub.on("QueueCreated", handleQueueCreated);

    return () => {
      kioskHub.off("ServiceWaitingNumChanged", handleServiceWaitingNumChanged);
      kioskHub.off("QueueCreated", handleQueueCreated);
    };
  }, [kioskHub, guid, queryClient]);

  useEffect(() => {
    const handleClickOutside = () => setShowUserDropdown(false);
    if (showUserDropdown) {
      document.addEventListener("click", handleClickOutside);
      return () => document.removeEventListener("click", handleClickOutside);
    }
  }, [showUserDropdown]);

  // Sync selected queue with form
  useEffect(() => {
    if (selectedQueue) {
      queueActionForm.setValue("selectedQueueGuid", selectedQueue.guid);
    } else {
      queueActionForm.setValue("selectedQueueGuid", undefined);
    }
  }, [selectedQueue, queueActionForm]);

  const sidebarItems = useSidebarItems({
    queues,
    missQueues,
    storedQueues,
    endedQueues,
  });

  useEffect(() => {
    if (selectedQueue) {
      const queueStillExists = queues.some(
        (q) => q.guid === selectedQueue.guid,
      );
      if (!queueStillExists) {
        setSelectedQueue(null);
        queueActionForm.setValue("selectedQueueGuid", undefined);
      }
    }
  }, [queues, selectedQueue, queueActionForm]);

  useEffect(() => {
    const maxPages = Math.max(
      1,
      Math.ceil(displayQueues.length / QueuesPerPageSOT),
    );
    if (currentPage > maxPages) {
      setCurrentPage(1);
    }
  }, [displayQueues.length, currentPage]);

  //enable it to update remark
  useEffect(() => {
    if (selectedQueue?.remarks) {
      setRemarks(selectedQueue.remarks);
    } else {
      setRemarks("");
    }
  }, [selectedQueue]);

  const LoadingPage = () => (
    <div className="fixed inset-0 bg-opacity-60 flex items-center justify-center z-50 backdrop-blur-sm">
      <div className="bg-white rounded-2xl p-8 flex flex-col items-center gap-6 shadow-2xl max-w-sm">
        <div className="relative">
          <div className="animate-spin rounded-full h-16 w-16 border-4 border-gray-200"></div>
          <div className="animate-spin rounded-full h-16 w-16 border-4 border-t-red-600 absolute top-0 left-0"></div>
        </div>
        <div className="text-center">
          <h3 className="text-xl font-bold text-gray-900 mb-2">
            Loading Queues
          </h3>
          <p className="text-sm text-gray-600">
            Page is loading due to connection issue...
          </p>
        </div>
      </div>
    </div>
  );

  return (
    <div className="w-full min-h-screen bg-gray-50 flex">
      <ActionSidebar activeTab="Active" sidebarItems={sidebarItems} />

      {/* Main Content */}
      <div className="flex-1 flex flex-col">
        {/* Header */}
        <header className="bg-white border-b border-gray-200 px-6 py-4">
          <div className="flex justify-between items-center">
            <h1 className="text-3xl font-bold">Active Queues</h1>
            <UserMenu username={username} />
          </div>
        </header>

        {/* Content Area */}
        <div className="flex-1 p-6">
          <div className="flex gap-6 h-full">
            {/* Use QueueTable Component - Left Side */}
            <QueueTable
              queues={displayQueues}
              selectedQueue={selectedQueue}
              onQueueSelect={setSelectedQueue}
              currentPage={currentPage}
              onPageChange={setCurrentPage}
              queuesPerPage={queuesPerPage}
              tableType="waiting"
              timeField="createTime" // Use createTime for active queues
            />

            {/* Right Panel - Queue Control (REFACTORED WITH USEFORM) */}
            <div className="w-80 space-y-6">
              {/* Queue Control Card */}
              <div className="bg-white rounded-lg border border-gray-200 p-6">
                <h3 className="font-semibold text-lg mb-2">Queue Control</h3>

                {/* Display form errors */}
                {queueActionForm.formState.errors.root && (
                  <div className="mb-4 p-2 bg-red-100 border border-red-300 rounded text-red-700 text-sm">
                    {queueActionForm.formState.errors.root.message}
                  </div>
                )}

                <form onSubmit={queueActionForm.handleSubmit(() => {})}>
                  <div className="grid grid-cols-3 gap-3">
                    {/* Call Next Button */}
                    {(() => {
                      const { isLoading, isDisabled } = getButtonState(
                        "callNext",
                        waitingQueues.length > 0,
                      );
                      return (
                        <button
                          type="button"
                          disabled={isDisabled}
                          className="bg-primary text-white py-3 px-3 text-sm font-medium rounded-md hover:hover:bg-hover transition-colors disabled:opacity-30 disabled:cursor-not-allowed cursor-pointer"
                          onClick={() => executeQueueAction("callNext")}
                        >
                          {isLoading ? "Calling..." : "Next"}
                        </button>
                      );
                    })()}

                    {/* Call Selected Button */}
                    {(() => {
                      const { isLoading } = getButtonState("callSelected");
                      const isDisabled = !canCallSelectedQueue();

                      return (
                        <button
                          type="button"
                          disabled={isDisabled}
                          className="bg-primary text-white py-3 px-3 text-sm font-medium rounded-md hover:hover:bg-hover transition-colors disabled:opacity-30 disabled:cursor-not-allowed cursor-pointer "
                          onClick={() =>
                            executeQueueAction(
                              "callSelected",
                              selectedQueue?.guid,
                            )
                          }
                        >
                          {isLoading ? "Calling..." : "Call"}
                        </button>
                      );
                    })()}

                    {/* End Queue Button */}
                    {(() => {
                      const { isLoading } = getButtonState(
                        "endQueue",
                        !!existingServingQueue,
                      );
                      const canPerformAction =
                        existingServingQueue &&
                        (!selectedQueue || isSelectedQueueServing());
                      const isDisabled =
                        !canPerformAction ||
                        isAnyActionInProgress ||
                        isRefreshing;
                      return (
                        <button
                          type="button"
                          disabled={isDisabled}
                          onClick={() => executeQueueAction("endQueue")}
                          className="bg-primary text-white py-3 px-3 text-sm font-medium rounded-md hover:hover:bg-hover transition-colors disabled:opacity-30 disabled:cursor-not-allowed cursor-pointer"
                        >
                          {isLoading ? "Ending..." : "End"}
                        </button>
                      );
                    })()}

                    {/* Store Queue Button */}
                    {(() => {
                      const { isLoading } = getButtonState(
                        "endQueue",
                        !!existingServingQueue,
                      );
                      const canPerformAction =
                        existingServingQueue &&
                        (!selectedQueue || isSelectedQueueServing());
                      const isDisabled =
                        !canPerformAction ||
                        isAnyActionInProgress ||
                        isRefreshing;
                      return (
                        <button
                          type="button"
                          disabled={isDisabled}
                          onClick={() => executeQueueAction("storeQueue")}
                          className="bg-primary text-white py-3 px-3 text-sm font-medium rounded-md hover:hover:bg-hover transition-colors disabled:opacity-30 disabled:cursor-not-allowed cursor-pointer"
                        >
                          {isLoading ? "Storing..." : "Store"}
                        </button>
                      );
                    })()}

                    {/* Miss Queue Button */}
                    {(() => {
                      const { isLoading } = getButtonState(
                        "endQueue",
                        !!existingServingQueue,
                      );
                      const canPerformAction =
                        existingServingQueue &&
                        (!selectedQueue || isSelectedQueueServing());
                      const isDisabled =
                        !canPerformAction ||
                        isAnyActionInProgress ||
                        isRefreshing;
                      return (
                        <button
                          type="button"
                          disabled={isDisabled}
                          onClick={() => executeQueueAction("missQueue")}
                          className="bg-primary text-white py-3 px-3 text-sm font-medium rounded-md hover:bg-hover transition-colors disabled:opacity-30 disabled:cursor-not-allowed cursor-pointer"
                        >
                          {isLoading ? "Missing..." : "Miss"}
                        </button>
                      );
                    })()}

                    {/* Transfer Button */}
                    {(() => {
                      const canPerformAction =
                        existingServingQueue &&
                        (!selectedQueue || isSelectedQueueServing());
                      const isDisabled =
                        !canPerformAction ||
                        isAnyActionInProgress ||
                        isRefreshing;
                      return (
                        <button
                          type="button"
                          disabled={isDisabled}
                          onClick={() => setShowTransferModal(true)}
                          className="bg-primary text-white py-3 px-3 text-sm font-medium rounded-md hover:bg-hover   transition-colors disabled:opacity-30 disabled:cursor-not-allowed cursor-pointer"
                        >
                          Transfer
                        </button>
                      );
                    })()}
                  </div>
                </form>
              </div>

              {/* Queue Details Card */}
              <div className="bg-white rounded-lg border border-gray-200 p-6">
                <h3 className="font-semibold text-lg mb-4">
                  Queue No.{" "}
                  <span className="font-bold">
                    {selectedQueue?.queueNumber || "-"}
                  </span>
                </h3>

                <div className="space-y-4">
                  <div>
                    <label className="block text-sm font-medium text-gray-700 mb-1">
                      Service
                    </label>
                    <input
                      className="w-full border border-gray-300 rounded-md px-3 py-2 bg-gray-50"
                      value={selectedQueue?.service?.name ?? ""}
                      readOnly
                    />
                  </div>

                  <div>
                    <label className="block text-sm font-medium text-gray-700 mb-1">
                      Remarks
                    </label>
                    <textarea
                      className={`w-full border border-gray-300 rounded-md px-3 py-2 resize-y max-h-[200px] ${!selectedQueue ? "bg-gray-100 " : ""}`}
                      value={remarks}
                      onChange={(e) => setRemarks(e.target.value)}
                      placeholder="Enter remarks here..."
                      disabled={!selectedQueue}
                    />
                  </div>

                  <div>
                    <button
                      onClick={handleEditRemarks}
                      disabled={editRemarksMutation.isPending || !selectedQueue}
                      className="w-full bg-primary hover:bg-hover disabled:opacity-30  text-white font-medium py-2 px-4 rounded-md transition-colors cursor-pointer"
                    >
                      {editRemarksMutation.isPending
                        ? "Updating..."
                        : "Update Remarks"}
                    </button>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>

      {/* Transfer Modal */}
      {showTransferModal && (
        <div className="fixed inset-0 bg-black bg-opacity-50 flex justify-center items-center z-50">
          <TransferQueue
            onClose={() => setShowTransferModal(false)}
            currentServiceGuid={existingServingQueue?.service?.guid}
          />
        </div>
      )}

      {isAppReady && <LoadingPage />}
    </div>
  );
};

export default ServicePoint2;
