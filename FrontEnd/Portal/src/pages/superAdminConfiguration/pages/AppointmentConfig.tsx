import { useState } from "react";
import { useQuery, useQueryClient } from "@tanstack/react-query";
import {
  getGlobalAppointmentSettingApi,
  EditAppointmentGlobalSettingApi,
} from "../../../api/appointment";
import { Pencil } from "lucide-react";
import EditModal, { FormField } from "../components/EditModal";
import {
  AppointmentSettingResponse,
  AppointmentGlobalSettingRequest,
} from "../../../types/Appointment";

const AppointmentConfig = () => {
  const queryClient = useQueryClient();
  const [isEditOpen, setIsEditOpen] = useState(false);
  const [selectedSetting, setSelectedSetting] =
    useState<AppointmentSettingResponse | null>(null);

  const {
    data: appointmentSetting,
    isLoading,
    error,
  } = useQuery({
    queryKey: ["appointmentGlobalSetting"],
    queryFn: getGlobalAppointmentSettingApi,
  });

  const handleEditClick = (setting: AppointmentSettingResponse) => {
    setSelectedSetting(setting);
    setIsEditOpen(true);
  };

  const handleEditConfirm = async (formData: Record<string, any>) => {
    if (!selectedSetting) return;

    const request: AppointmentGlobalSettingRequest = {
      startTimeSG: formData.startTimeSG,
      intervalMins: Number(formData.intervalMins),
      timeslotNumber: Number(formData.timeslotNumber),
      appointmentPerSlot: Number(formData.appointmentPerSlot),
      availableDaysAhead: Number(formData.availableDaysAhead),
      blockOutDays: Number(formData.blockOutDays),
      earlyThresholdMins: Number(formData.earlyThresholdMins),
      lateThresholdMins: Number(formData.lateThresholdMins),
      filterMondays: formData.dayFilters.filterMondays,
      filterTuesdays: formData.dayFilters.filterTuesdays,
      filterWednesdays: formData.dayFilters.filterWednesdays,
      filterThursdays: formData.dayFilters.filterThursdays,
      filterFridays: formData.dayFilters.filterFridays,
      filterSaturdays: formData.dayFilters.filterSaturdays,
      filterSundays: formData.dayFilters.filterSundays,
    };

    await EditAppointmentGlobalSettingApi(request);
    queryClient.invalidateQueries({ queryKey: ["appointmentGlobalSetting"] });
  };

  const getEditFields = (): FormField[] => {
    if (!selectedSetting) return [];

    return [
      {
        name: "startTimeSG",
        label: "Start Time (SG)",
        type: "text",
        value: selectedSetting.startTimeSG,
        required: true,
        placeholder: "HH:mm:ss format (e.g., 09:00:00)",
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
        required: true,
        placeholder: "Enter interval in minutes",
        min: 0,
        max: 1440,
      },
      {
        name: "timeslotNumber",
        label: "Number of Timeslots",
        type: "number",
        value: selectedSetting.timeslotNumber,
        required: true,
        placeholder: "Enter number of timeslots",
        min: 0,
        max: 1440,
      },
      {
        name: "appointmentPerSlot",
        label: "Appointments Per Slot",
        type: "number",
        value: selectedSetting.appointmentPerSlot,
        required: true,
        placeholder: "Enter appointments per slot",
        min: 0,
        max: 1000,
      },
      {
        name: "availableDaysAhead",
        label: "Available Days Ahead",
        type: "number",
        value: selectedSetting.availableDaysAhead,
        required: true,
        placeholder: "Enter available days ahead",
        min: 0,
        max: 365,
      },
      {
        name: "blockOutDays",
        label: "Block Out Days",
        type: "number",
        value: selectedSetting.blockOutDays,
        required: true,
        placeholder: "Enter block out days",
        min: 0,
        max: 365,
      },
      {
        name: "earlyThresholdMins",
        label: "Early Threshold (Minutes)",
        type: "number",
        value: selectedSetting.earlyThresholdMins,
        required: true,
        placeholder: "Enter early threshold in minutes",
        min: 0,
        max: 1000,
      },
      {
        name: "lateThresholdMins",
        label: "Late Threshold (Minutes)",
        type: "number",
        value: selectedSetting.lateThresholdMins,
        required: true,
        placeholder: "Enter late threshold in minutes",
        min: 0,
        max: 120,
      },
      {
        name: "dayFilters",
        label: "Block Out Days",
        type: "text",
        value: {
          filterMondays: selectedSetting.filterMondays,
          filterTuesdays: selectedSetting.filterTuesdays,
          filterWednesdays: selectedSetting.filterWednesdays,
          filterThursdays: selectedSetting.filterThursdays,
          filterFridays: selectedSetting.filterFridays,
          filterSaturdays: selectedSetting.filterSaturdays,
          filterSundays: selectedSetting.filterSundays,
        },
        required: true,
        renderCustom: (value, onChange, disabled) => {
          const currentValue = value || {
            filterMondays: selectedSetting.filterMondays,
            filterTuesdays: selectedSetting.filterTuesdays,
            filterWednesdays: selectedSetting.filterWednesdays,
            filterThursdays: selectedSetting.filterThursdays,
            filterFridays: selectedSetting.filterFridays,
            filterSaturdays: selectedSetting.filterSaturdays,
            filterSundays: selectedSetting.filterSundays,
          };

          const days = [
            { key: "filterSundays", label: "Sunday" },
            { key: "filterMondays", label: "Monday" },
            { key: "filterTuesdays", label: "Tuesday" },
            { key: "filterWednesdays", label: "Wednesday" },
            { key: "filterThursdays", label: "Thursday" },
            { key: "filterFridays", label: "Friday" },
            { key: "filterSaturdays", label: "Saturday" },
          ];

          return (
            <div className="space-y-3">
              {days.map((day) => (
                <div
                  key={day.key}
                  className="flex items-center gap-3 p-3 border border-gray-200 rounded-md bg-gray-50"
                >
                  <input
                    type="checkbox"
                    id={`day-${day.key}`}
                    checked={currentValue[day.key] || false}
                    onChange={(e) => {
                      onChange({
                        ...currentValue,
                        [day.key]: e.target.checked,
                      });
                    }}
                    disabled={disabled}
                    className="w-4 h-4 text-blue-600 border-gray-300 rounded focus:ring-blue-500"
                  />
                  <label
                    htmlFor={`day-${day.key}`}
                    className="ml-3 text-sm text-gray-800 cursor-pointer"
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

  return (
    <>
      {isLoading && (
        <div className="flex items-center justify-center p-12">
          <div className="text-gray-500">Loading...</div>
        </div>
      )}

      {error && (
        <div className="flex items-center justify-center p-12">
          <div className="text-red-500">Error: {error.message}</div>
        </div>
      )}

      {!isLoading && !error && !appointmentSetting && (
        <div className="flex items-center justify-center p-12">
          <div className="text-gray-500">No configuration found</div>
        </div>
      )}

      {!isLoading && !error && appointmentSetting && (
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
                  Start Time (SG)
                </td>
                <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                  {appointmentSetting.startTimeSG}
                </td>
              </tr>
              <tr className="border-b border-gray-200 bg-gray-100 hover:bg-gray-100">
                <td className="px-6 py-4 text-sm font-semibold text-gray-800 border-r border-gray-200">
                  Interval (Minutes)
                </td>
                <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                  {appointmentSetting.intervalMins}
                </td>
              </tr>
              <tr className="border-b border-gray-200 bg-white hover:bg-gray-100">
                <td className="px-6 py-4 text-sm font-semibold text-gray-800 border-r border-gray-200">
                  Number of Timeslots
                </td>
                <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                  {appointmentSetting.timeslotNumber}
                </td>
              </tr>
              <tr className="border-b border-gray-200 bg-gray-100 hover:bg-gray-100">
                <td className="px-6 py-4 text-sm font-semibold text-gray-800 border-r border-gray-200">
                  Appointments Per Slot
                </td>
                <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                  {appointmentSetting.appointmentPerSlot}
                </td>
              </tr>
              <tr className="border-b border-gray-200 bg-white hover:bg-gray-100">
                <td className="px-6 py-4 text-sm font-semibold text-gray-800 border-r border-gray-200">
                  Available Days Ahead
                </td>
                <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                  {appointmentSetting.availableDaysAhead}
                </td>
              </tr>
              <tr className="border-b border-gray-200 bg-gray-100 hover:bg-gray-100">
                <td className="px-6 py-4 text-sm font-semibold text-gray-800 border-r border-gray-200">
                  Block Out Days
                </td>
                <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                  {appointmentSetting.blockOutDays}
                </td>
              </tr>
              <tr className="border-b border-gray-200 bg-white hover:bg-gray-100">
                <td className="px-6 py-4 text-sm font-semibold text-gray-800 border-r border-gray-200">
                  Early Threshold (Minutes)
                </td>
                <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                  {appointmentSetting.earlyThresholdMins}
                </td>
              </tr>
              <tr className="border-b border-gray-200 bg-gray-100 hover:bg-gray-100">
                <td className="px-6 py-4 text-sm font-semibold text-gray-800 border-r border-gray-200">
                  Late Threshold (Minutes)
                </td>
                <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                  {appointmentSetting.lateThresholdMins}
                </td>
              </tr>
              <tr className="border-b border-gray-200 bg-white hover:bg-gray-100">
                <td className="px-6 py-4 text-sm font-semibold text-gray-800 border-r border-gray-200">
                  Block days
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
              <tr className="border-b border-gray-200 bg-gray-100 hover:bg-gray-100">
                <td className="px-6 py-4 text-sm font-semibold text-gray-800 border-r border-gray-200">
                  Is Global Setting
                </td>
                <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                  <span
                    className={`inline-flex items-center px-2 py-1 rounded text-xs font-medium ${
                      appointmentSetting.isGlobalSetting
                        ? "bg-green-100 text-green-700"
                        : "bg-gray-100 text-gray-700"
                    }`}
                  >
                    {appointmentSetting.isGlobalSetting ? "Yes" : "No"}
                  </span>
                </td>
              </tr>
            </tbody>
          </table>
          <div className="flex justify-end">
            <button
              onClick={() => handleEditClick(appointmentSetting)}
              className="flex items-center gap-2 px-4 py-2 bg-primary text-white text-sm rounded hover:bg-blue-950 transition-colors cursor-pointer"
            >
              <Pencil size={16} />
              Edit Configuration
            </button>
          </div>
        </div>
      )}

      <EditModal
        isOpen={isEditOpen}
        onClose={() => setIsEditOpen(false)}
        title="Edit Appointment Configuration"
        fields={getEditFields()}
        onConfirm={handleEditConfirm}
      />
    </>
  );
};

export default AppointmentConfig;
