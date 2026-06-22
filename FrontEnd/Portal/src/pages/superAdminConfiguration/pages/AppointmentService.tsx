import { useState } from "react";
import { useQuery, useQueryClient, useMutation } from "@tanstack/react-query";
import {
  getAppointmentFromServiceApi,
  EditAppointmentServiceSettingApi,
  DeleteAppointmentServiceApi,
  getGlobalAppointmentSettingApi,
} from "../../../api/appointment";
import { fetchServiceListApi } from "../../../api/configuration";
import { Pencil, Trash2 } from "lucide-react";
import EditModal, { FormField } from "../components/EditModal";
import DeleteModal from "../components/DeleteModal";
import {
  AppointmentSettingResponse,
  AppointmentServiceSettingRequest,
} from "../../../types/Appointment";

const AppointmentServiceConfig = () => {
  const queryClient = useQueryClient();
  const [isEditOpen, setIsEditOpen] = useState(false);
  const [isDeleteOpen, setIsDeleteOpen] = useState(false);
  const [selectedSetting, setSelectedSetting] =
    useState<AppointmentSettingResponse | null>(null);
  const [selectedServiceGuid, setSelectedServiceGuid] = useState<string>("");

  // Fetch available services
  const { data: services } = useQuery({
    queryKey: ["servicesType"],
    queryFn: fetchServiceListApi,
  });

  // Fetch global setting (likely already cached)
  const { data: globalSetting } = useQuery({
    queryKey: ["appointmentGlobalSetting"],
    queryFn: getGlobalAppointmentSettingApi,
  });

  // Fetch appointment settings for selected service
  const {
    data: appointmentSetting,
    isLoading,
    error,
  } = useQuery({
    queryKey: ["appointmentServiceSetting", selectedServiceGuid],
    queryFn: () => getAppointmentFromServiceApi(selectedServiceGuid),
    enabled: !!selectedServiceGuid,
  });

  // Delete mutation
  const deleteMutation = useMutation({
    mutationFn: (serviceGuid: string) =>
      DeleteAppointmentServiceApi(serviceGuid),
    onSuccess: () => {
      queryClient.invalidateQueries({
        queryKey: ["appointmentServiceSetting", selectedServiceGuid],
      });
      setSelectedServiceGuid("");
    },
  });

  const handleServiceChange = (e: React.ChangeEvent<HTMLSelectElement>) => {
    setSelectedServiceGuid(e.target.value);
  };

  const handleEditClick = (setting: AppointmentSettingResponse) => {
    setSelectedSetting(setting);
    setIsEditOpen(true);
  };

  const handleDeleteClick = () => {
    setIsDeleteOpen(true);
  };

  const handleDeleteConfirm = async () => {
    if (!selectedServiceGuid) return;
    await deleteMutation.mutateAsync(selectedServiceGuid);
  };

  const handleEditConfirm = async (formData: Record<string, any>) => {
    if (!selectedSetting || !selectedServiceGuid) return;

    const usingGlobal = formData.dayFilters?.useGlobal ?? true;

    const request: AppointmentServiceSettingRequest = {
      serviceGuid: selectedServiceGuid,
      startTimeSG: formData.startTimeSG,
      intervalMins:
        formData.intervalMins === "" || formData.intervalMins === null
          ? null
          : Number(formData.intervalMins),
      timeslotNumber:
        formData.timeslotNumber === "" || formData.timeslotNumber === null
          ? null
          : Number(formData.timeslotNumber),
      appointmentPerSlot:
        formData.appointmentPerSlot === "" ||
          formData.appointmentPerSlot === null
          ? null
          : Number(formData.appointmentPerSlot),
      availableDaysAhead:
        formData.availableDaysAhead === "" ||
          formData.availableDaysAhead === null
          ? null
          : Number(formData.availableDaysAhead),
      blockOutDays:
        formData.blockOutDays === "" || formData.blockOutDays === null
          ? null
          : Number(formData.blockOutDays),
      earlyThresholdMins:
        formData.earlyThresholdMins === "" ||
          formData.earlyThresholdMins === null
          ? null
          : Number(formData.earlyThresholdMins),
      lateThresholdMins:
        formData.lateThresholdMins === "" || formData.lateThresholdMins === null
          ? null
          : Number(formData.lateThresholdMins),
      filterMondays: usingGlobal ? null : formData.dayFilters.filterMondays,
      filterTuesdays: usingGlobal ? null : formData.dayFilters.filterTuesdays,
      filterWednesdays: usingGlobal
        ? null
        : formData.dayFilters.filterWednesdays,
      filterThursdays: usingGlobal ? null : formData.dayFilters.filterThursdays,
      filterFridays: usingGlobal ? null : formData.dayFilters.filterFridays,
      filterSaturdays: usingGlobal ? null : formData.dayFilters.filterSaturdays,
      filterSundays: usingGlobal ? null : formData.dayFilters.filterSundays,
    };

    await EditAppointmentServiceSettingApi(request);
    queryClient.invalidateQueries({
      queryKey: ["appointmentServiceSetting", selectedServiceGuid],
    });
  };

  const getEditFields = (): FormField[] => {
    if (!selectedSetting) return [];

    return [
      {
        name: "startTimeSG",
        label: "Start Time (SG)",
        type: "text",
        //value: selectedSetting.startTimeSG,
        value: selectedSetting.startTimeSG ||
          globalSetting?.startTimeSG ||
          "09:00:00",
        placeholder: "00:00:00",
        pattern: "^([01]?[0-9]|2[0-3]):[0-5][0-9]:[0-5][0-9]$",
        validate: (value) => {
          if (!value) return undefined;
          const timeRegex = /^([01]?[0-9]|2[0-3]):[0-5][0-9]:[0-5][0-9]$/;
          if (!timeRegex.test(value)) {
            return "Time must be in 24-hour format (00:00:00 to 23:59:59)";
          }
          return undefined;
        },
      },
      {
        name: "intervalMins",
        label: "Interval (Minutes)",
        type: "number",
        value: selectedSetting.intervalMins,
        placeholder: "Enter interval in minutes",
        min: 0,
        max: 1440,
      },
      {
        name: "timeslotNumber",
        label: "Number of Timeslots",
        type: "number",
        value: selectedSetting.timeslotNumber,
        placeholder: "Enter number of timeslots",
        min: 0,
        max: 100,
      },
      {
        name: "appointmentPerSlot",
        label: "Appointments Per Slot",
        type: "number",
        value: selectedSetting.appointmentPerSlot,
        placeholder: "Enter appointments per slot",
        min: 0,
        max: 50,
      },
      {
        name: "availableDaysAhead",
        label: "Available Days Ahead",
        type: "number",
        value: selectedSetting.availableDaysAhead,
        placeholder: "Enter available days ahead",
        min: 0,
        max: 365,
      },
      {
        name: "blockOutDays",
        label: "Block Out Days",
        type: "number",
        value: selectedSetting.blockOutDays,
        placeholder: "Enter block out days",
        min: 0,
        max: 365,
      },
      {
        name: "earlyThresholdMins",
        label: "Early Threshold (Minutes)",
        type: "number",
        value: selectedSetting.earlyThresholdMins,
        placeholder: "Enter early threshold in minutes",
        min: 0,
        max: 1440,
      },
      {
        name: "lateThresholdMins",
        label: "Late Threshold (Minutes)",
        type: "number",
        value: selectedSetting.lateThresholdMins,
        placeholder: "Enter late threshold in minutes",
        min: 0,
        max: 1440,
      },
      {
        name: "dayFilters",
        label: "Block Out Days",
        type: "text",
        value: {
          useGlobal: selectedSetting.filterMondays === null,
          filterMondays:
            selectedSetting.filterMondays ??
            globalSetting?.filterMondays ??
            false,
          filterTuesdays:
            selectedSetting.filterTuesdays ??
            globalSetting?.filterTuesdays ??
            false,
          filterWednesdays:
            selectedSetting.filterWednesdays ??
            globalSetting?.filterWednesdays ??
            false,
          filterThursdays:
            selectedSetting.filterThursdays ??
            globalSetting?.filterThursdays ??
            false,
          filterFridays:
            selectedSetting.filterFridays ??
            globalSetting?.filterFridays ??
            false,
          filterSaturdays:
            selectedSetting.filterSaturdays ??
            globalSetting?.filterSaturdays ??
            false,
          filterSundays:
            selectedSetting.filterSundays ??
            globalSetting?.filterSundays ??
            false,
        },
        renderCustom: (value, onChange, disabled) => {
          const days = [
            { key: "filterSundays", label: "Sunday" },
            { key: "filterMondays", label: "Monday" },
            { key: "filterTuesdays", label: "Tuesday" },
            { key: "filterWednesdays", label: "Wednesday" },
            { key: "filterThursdays", label: "Thursday" },
            { key: "filterFridays", label: "Friday" },
            { key: "filterSaturdays", label: "Saturday" },
          ];

          const isUsingGlobal = value?.useGlobal ?? true;

          return (
            <div className="space-y-3">
              <div className="flex items-center gap-1 p-1 border border-white rounded-md ">
                <input
                  type="checkbox"
                  id="useGlobal"
                  checked={isUsingGlobal}
                  onChange={(e) => {
                    onChange({
                      ...value,
                      useGlobal: e.target.checked,
                    });
                  }}
                  disabled={disabled}
                  className="w-4 h-4 text-blue-600 border-gray-300 rounded focus:ring-blue-500"
                />
                <label
                  htmlFor="useGlobal"
                  className="ml-1 text-sm font-semibold text-black cursor-pointer"
                >
                  Use default global configuration
                </label>
              </div>

              {days.map((day) => (
                <div
                  key={day.key}
                  className="flex items-center gap-3 p-3 border border-gray-200 rounded-md bg-gray-50"
                >
                  <input
                    type="checkbox"
                    id={`day-${day.key}`}
                    checked={value?.[day.key] || false}
                    onChange={(e) => {
                      onChange({
                        ...value,
                        [day.key]: e.target.checked,
                      });
                    }}
                    disabled={disabled || isUsingGlobal}
                    className="w-4 h-4 text-blue-600 border-gray-300 rounded focus:ring-blue-500 disabled:opacity-50"
                  />
                  <label
                    htmlFor={`day-${day.key}`}
                    className={`ml-3 text-sm cursor-pointer ${isUsingGlobal ? "text-gray-400" : "text-gray-800"}`}
                  >
                    {day.label}
                  </label>
                </div>
              ))}
            </div>
          );
        },
      },
    ];
  };

  const formatAvailableDays = (setting: AppointmentSettingResponse) => {
    const days = [];
    if (setting.filterMondays) days.push("Mon");
    if (setting.filterTuesdays) days.push("Tue");
    if (setting.filterWednesdays) days.push("Wed");
    if (setting.filterThursdays) days.push("Thu");
    if (setting.filterFridays) days.push("Fri");
    if (setting.filterSaturdays) days.push("Sat");
    if (setting.filterSundays) days.push("Sun");

    return days.length > 0 ? days.join(", ") : "None";
  };

  const selectedServiceName =
    services?.find((s) => s.guid === selectedServiceGuid)?.name || "";

  const showSettingOrGlobalValue = (
    serviceValue: any,
    globalValue: any
  ) => {
    const isGlobal = serviceValue === null || serviceValue === undefined;

    return isGlobal ? (
      <>
        <span className="text-gray-400">
          {globalValue} (Inherited from Global)
        </span>
      </>
    ) : (
      serviceValue
    );
  };

  return (
    <>
      {/* Service Selector */}
      <div className="bg-white rounded-lg shadow p-2">
        <label className="block text-sm font-semibold text-gray-700 mb-2">
          Service: <span className="text-red-500">*</span>
        </label>
        <select
          value={selectedServiceGuid}
          onChange={handleServiceChange}
          className="w-full px-4 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
        >
          <option value="">-- Select a Service for configuration --</option>
          {services
            ?.filter((service) => service.allowAppointments === true)
            .map((service) => (
              <option key={service.guid} value={service.guid}>
                {service.name}
              </option>
            ))}
        </select>
      </div>

      {/* Loading State */}
      {isLoading && selectedServiceGuid && (
        <div className="flex items-center justify-center p-12">
          <div className="text-gray-500">Loading configuration...</div>
        </div>
      )}

      {/* Error State */}
      {error && selectedServiceGuid && (
        <div className="flex items-center justify-center p-12">
          <div className="text-red-500">Error: {error.message}</div>
        </div>
      )}

      {/* No Service Selected */}
      {!selectedServiceGuid && (
        <div className="flex items-center justify-center p-12">
          <div className="text-gray-500">
            Please select a service to view configuration
          </div>
        </div>
      )}

      {/* Configuration Table */}
      {!isLoading && !error && appointmentSetting && selectedServiceGuid && (
        <div className="overflow-x-auto">
          <table className="w-full">
            <thead>
              <tr className="bg-primary border-b border-gray-200">
                <th className="table-header-cell px-6 py-3 text-middle text-sm border-r border-gray-200">
                  Setting
                </th>
                <th className="table-header-cell px-6 py-3 text-middle text-sm border-r border-gray-200">
                  Value
                </th>
              </tr>
            </thead>
            <tbody>
              <tr className="border-b border-gray-200 bg-white hover:bg-gray-100">
                <td className="px-6 py-4 text-sm font-semibold text-gray-800 border-r border-gray-200">
                  Service Name
                </td>
                <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                  {selectedServiceName}
                </td>
              </tr>
              <tr className="border-b border-gray-200 bg-gray-100 hover:bg-gray-100">
                <td className="px-6 py-4 text-sm font-semibold text-gray-800 border-r border-gray-200">
                  Start Time (SG)
                </td>
                <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                  {/* {appointmentSetting.startTimeSG} */}
                  {/* {appointmentSetting.startTimeSG ?? globalSetting?.startTimeSG} */}
                  {showSettingOrGlobalValue(
                    appointmentSetting.startTimeSG,
                    globalSetting?.startTimeSG
                  )}
                </td>
              </tr>
              <tr className="border-b border-gray-200 bg-white hover:bg-gray-100">
                <td className="px-6 py-4 text-sm font-semibold text-gray-800 border-r border-gray-200">
                  Interval (Minutes)
                </td>
                <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                  {/* {appointmentSetting.intervalMins} */}
                  {/* {appointmentSetting.intervalMins ?? globalSetting?.intervalMins} */}
                  {showSettingOrGlobalValue(
                    appointmentSetting.intervalMins,
                    globalSetting?.intervalMins
                  )}
                </td>
              </tr>
              <tr className="border-b border-gray-200 bg-gray-100 hover:bg-gray-100">
                <td className="px-6 py-4 text-sm font-semibold text-gray-800 border-r border-gray-200">
                  Number of Timeslots
                </td>
                <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                  {/* {appointmentSetting.timeslotNumber} */}
                  {showSettingOrGlobalValue(
                    appointmentSetting.timeslotNumber,
                    globalSetting?.timeslotNumber
                  )}
                </td>
              </tr>
              <tr className="border-b border-gray-200 bg-white hover:bg-gray-100">
                <td className="px-6 py-4 text-sm font-semibold text-gray-800 border-r border-gray-200">
                  Appointments Per Slot
                </td>
                <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                  {/* {appointmentSetting.appointmentPerSlot} */}
                  {showSettingOrGlobalValue(
                    appointmentSetting.appointmentPerSlot,
                    globalSetting?.appointmentPerSlot
                  )}
                </td>
              </tr>
              <tr className="border-b border-gray-200 bg-gray-100 hover:bg-gray-100">
                <td className="px-6 py-4 text-sm font-semibold text-gray-800 border-r border-gray-200">
                  Available Days Ahead
                </td>
                <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                  {/* {appointmentSetting.availableDaysAhead} */}
                  {showSettingOrGlobalValue(
                    appointmentSetting.availableDaysAhead,
                    globalSetting?.availableDaysAhead
                  )}
                </td>
              </tr>
              <tr className="border-b border-gray-200 bg-white hover:bg-gray-100">
                <td className="px-6 py-4 text-sm font-semibold text-gray-800 border-r border-gray-200">
                  Block Out Days
                </td>
                <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                  {/* {appointmentSetting.blockOutDays} */}
                  {showSettingOrGlobalValue(
                    appointmentSetting.blockOutDays,
                    globalSetting?.blockOutDays
                  )}
                </td>
              </tr>
              <tr className="border-b border-gray-200 bg-gray-100 hover:bg-gray-100">
                <td className="px-6 py-4 text-sm font-semibold text-gray-800 border-r border-gray-200">
                  Early Threshold (Minutes)
                </td>
                <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                  {appointmentSetting.earlyThresholdMins}
                </td>
              </tr>
              <tr className="border-b border-gray-200 bg-white hover:bg-gray-100">
                <td className="px-6 py-4 text-sm font-semibold text-gray-800 border-r border-gray-200">
                  Late Threshold (Minutes)
                </td>
                <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                  {appointmentSetting.lateThresholdMins}
                </td>
              </tr>
              <tr className="border-b border-gray-200 bg-gray-100 hover:bg-gray-100">
                <td className="px-6 py-4 text-sm font-semibold text-gray-800 border-r border-gray-200">
                  Block Days
                </td>
                <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                  <div className="flex flex-wrap gap-2">
                    {formatAvailableDays(appointmentSetting)
                      .split(", ")
                      .map((day, idx) => (
                        <span
                          key={idx}
                          className="inline-flex items-center px-2 py-1 rounded bg-blue-100 text-blue-700 text-xs"
                        >
                          {day}
                        </span>
                      ))}
                  </div>
                </td>
              </tr>
            </tbody>
          </table>
          <div className="flex justify-end gap-2 mt-4">
            <button
              onClick={() => handleEditClick(appointmentSetting)}
              className="flex items-center gap-2 px-4 py-3 bg-primary text-white text-sm rounded hover:bg-blue-950 transition-colors cursor-pointer"
            >
              <Pencil size={16} />
              Edit Configuration
            </button>
            <button
              onClick={() => handleDeleteClick()}
              className="flex items-center gap-2 px-4 py-3 bg-primary text-white text-sm rounded hover:bg-blue-950 transition-colors cursor-pointer"
            >
              <Trash2 size={16} />
              Delete
            </button>
          </div>
        </div>
      )}

      <EditModal
        isOpen={isEditOpen}
        onClose={() => setIsEditOpen(false)}
        title="Edit Service Appointment Configuration"
        fields={getEditFields()}
        onConfirm={handleEditConfirm}
      />

      <DeleteModal
        isOpen={isDeleteOpen}
        onClose={() => setIsDeleteOpen(false)}
        itemName={selectedServiceName}
        onConfirm={handleDeleteConfirm}
      />
    </>
  );
};

export default AppointmentServiceConfig;
