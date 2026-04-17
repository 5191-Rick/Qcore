import { useEffect, useState } from "react";
import { Allotment } from "allotment";
import "allotment/dist/style.css";
import DatePicker from "react-datepicker";
import "react-datepicker/dist/react-datepicker.css";
import {
  getDateOnlyString,
  fetchServicesTypeApi,
  GetAppointmentReportApi,
  GetAppointmentReportExcelApi,
  getDateTimeString,
} from "../../../../api/reportApi";
import { TypeofServices } from "../../../../types/Queue";
import {
  AppointmentReportDto,
  AppointmentReportItem,
} from "../../../../types/Report";
import { FaFileExcel } from "react-icons/fa";
//import Select, { components, MultiValue } from "react-select";
import Select, { components } from "react-select";

const AppointmentReport: React.FC = () => {
  const [startDate, setStartDate] = useState<Date>(new Date());
  const [endDate, setEndDate] = useState<Date>(new Date());

  const [services, setServices] = useState<TypeofServices[]>([]);
  const [selectedServiceIds, setSelectedServiceIds] = useState<string[]>([]);

  const [reportData, setReportData] = useState<AppointmentReportDto | null>(
    null,
  );
  const [loadingReport, setLoadingReport] = useState(false);
  const [loadingExcel, setLoadingExcel] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [contact, setContact] = useState<string>("");

  // Load services on mount
  useEffect(() => {
    async function loadServices() {
      try {
        const list = await fetchServicesTypeApi();
        setServices(list);
        //if (list.length > 0) setSelectedServiceIds([list[0].guid]);
      } catch (err) {
        console.error("Failed to fetch services:", err);
      }
    }
    loadServices();
  }, []);

  const handleSearch = async () => {
    if (selectedServiceIds.length === 0) {
      alert("Please select at least one service.");
      return;
    }

    setLoadingReport(true);
    setError(null);

    try {
      const data = await GetAppointmentReportApi(
        startDate,
        endDate,
        selectedServiceIds,
        contact,
      );
      setReportData(data);
    } catch (err) {
      console.error("Failed to fetch report:", err);
      setError("Failed to load report data");
    } finally {
      setLoadingReport(false);
    }
  };

  const handleExportExcel = async () => {
    if (selectedServiceIds.length === 0) {
      alert("Please select at least one service.");
      return;
    }

    setLoadingExcel(true);
    setError(null);

    try {
      await GetAppointmentReportExcelApi(
        startDate,
        endDate,
        selectedServiceIds,
        contact,
      );
    } catch (err) {
      console.error("Failed to export excel:", err);
      setError("Failed to export excel");
    } finally {
      setLoadingExcel(false);
    }
  };

  const getReportDateRange = (): string => {
    if (!reportData) return "";
    return `From ${getDateOnlyString(new Date(reportData.startDate))} to ${getDateOnlyString(
      new Date(reportData.endDate),
    )}`;
  };


  /* const formatDateTime = (dateValue?: string | Date | null) => {
    if (!dateValue) return "-";

    const date =
      typeof dateValue === "string" ? new Date(dateValue) : dateValue;

    return new Intl.DateTimeFormat("en-US", {
      year: "numeric",
      month: "numeric",
      day: "numeric",
      hour: "2-digit",
      minute: "2-digit",
      second: "2-digit",
      hour12: true,
    }).format(date);
  }; */

  /* const formatDateTimeParts = (dateValue?: string | Date | null) => {
    if (!dateValue) return { date: "-", time: "" };

    const date =
      typeof dateValue === "string" ? new Date(dateValue) : dateValue;

    const datePart = new Intl.DateTimeFormat("en-US", {
      year: "numeric",
      month: "numeric",
      day: "numeric",
    }).format(date);

    const timePart = new Intl.DateTimeFormat("en-US", {
      hour: "2-digit",
      minute: "2-digit",
      second: "2-digit",
      hour12: true,
    }).format(date);

    return { date: datePart, time: timePart };
  }; */

  type ServiceOption = {
    value: string;
    label: string;
  };

  const selectAllOption = { value: "ALL", label: "Select All" };
  const serviceOptions: ServiceOption[] = services.map((s) => ({
    value: s.guid,
    label: s.name,
  }));
  const options = [selectAllOption, ...serviceOptions];
  const handleServiceChange = (
    selectedOptions: readonly ServiceOption[] | null,
  ) => {
    if (!selectedOptions) {
      setSelectedServiceIds([]);
      return;
    }
    const values = selectedOptions.map((opt) => opt.value);
    if (values.includes("ALL")) {
      if (selectedServiceIds.length === services.length) {
        // unselect all
        setSelectedServiceIds([]);
      } else {
        // select all
        setSelectedServiceIds(services.map((s) => s.guid));
      }
    } else {
      setSelectedServiceIds(values);
    }
  };

  const MultiValueContainer = (props: any) => {
    const selectedCount = props.getValue().length;

    if (selectedCount > 2) {
      if (props.index === 0) {
        return (
          <components.MultiValue {...props}>
            {selectedCount} services selected
          </components.MultiValue>
        );
      }
      return null;
    }

    return <components.MultiValue {...props} />;
  };

  return (
    <Allotment vertical minSize={250} defaultSizes={[250, 600]}>
      {/* Filter Panel  <Allotment vertical={true} minSize={200} defaultSizes={[150,300]}> */}
      <div className="bg-white p-3 mt-4 h-full overflow-auto">
        <div className="ml-15">
          {/* Row 1 */}
          <div className="grid grid-cols-12 gap-6 mb-4 items-end">
            {/* Date Range */}
            <div className="col-span-7 flex flex-col justify-end">
              <label className="text-md font-medium text-gray-700 mb-1">
                Date Range
              </label>

              {/* small labels */}
              <div className="grid grid-cols-12 gap-3 mb-1">
                <div className="col-span-5 text-xs text-gray-500">
                  Start Date
                </div>
                <div className="col-span-7 text-xs text-gray-500">End Date</div>
              </div>

              {/* inputs row */}
              <div className="flex gap-18">
                <DatePicker
                  selected={startDate}
                  onChange={(date: Date | null) => date && setStartDate(date)}
                  selectsStart
                  startDate={startDate}
                  endDate={endDate}
                  // maxDate={new Date()}
                  dateFormat="yyyy-MM-dd"
                  popperPlacement="right"
                  className="w-full border border-gray-300 rounded px-3 py-2 text-sm"
                />

                <DatePicker
                  selected={endDate}
                  onChange={(date: Date | null) => date && setEndDate(date)}
                  selectsEnd
                  startDate={startDate}
                  endDate={endDate}
                  minDate={startDate}
                  //maxDate={new Date()}
                  dateFormat="yyyy-MM-dd"
                  popperPlacement="right"
                  className="w-full border border-gray-300 rounded px-3 py-2 text-sm"
                />
              </div>
            </div>

            {/* Contact */}
            <div className="col-span-4 flex flex-col justify-end">
              <label className="text-md font-medium text-gray-700 mb-2">
                Contact
              </label>

              {/* spacer to match Start/End label height */}
              <div className="h-[15px]" />

              <input
                type="text"
                value={contact}
                onChange={(e) => setContact(e.target.value)}
                placeholder="Enter contact"
                className="w-full border border-gray-300 rounded px-3 text-sm h-[38px] mb-1"
              />
            </div>
          </div>

          {/* Row 2 - Service */}
          <div className="mb-4">
            <label className="block text-md font-medium text-gray-700 mb-1">
              Services
            </label>
            <div className="w-[45%]">
              <Select
                isMulti
                options={options}
                value={options.filter((opt) =>
                  selectedServiceIds.includes(opt.value),
                )}
                onChange={handleServiceChange}
                closeMenuOnSelect={false}
                hideSelectedOptions={false}
                // components={{ MultiValue: MultiValueContainer }}
                components={{
                  MultiValue: MultiValueContainer,
                  MultiValueRemove: () => null,
                }}
                isClearable
                className="basic-multi-select"
                classNamePrefix="select"
                placeholder="Select services..."
                menuPortalTarget={document.body}
                menuPosition="fixed"
                styles={{
                  menuPortal: (base) => ({ ...base, zIndex: 9999 }),
                }}
              />
            </div>
          </div>

          {/* Row 3 - Buttons */}
          <div className="flex gap-3 mt-2">
            <button
              onClick={handleSearch}
              disabled={loadingReport}
              className="px-8 py-2 bg-primary text-white text-sm rounded hover:bg-red-700 disabled:bg-gray-300 disabled:cursor-not-allowed cursor-pointer transition-colors"
            >
              {loadingReport ? "Loading..." : "View Report"}
            </button>
            <button
              onClick={handleExportExcel}
              disabled={loadingExcel}
              className="btn-icon btn-icon-edit px-8 py-2 bg-green-800 text-white text-sm rounded hover:bg-green-900 disabled:bg-gray-300 disabled:cursor-not-allowed cursor-pointer transition-colors"
            >
              <FaFileExcel></FaFileExcel>&nbsp;{" "}
              {loadingExcel ? "Loading..." : "Export Excel"}
            </button>
          </div>
        </div>
      </div>

      {/* Report Table */}
      <div className="h-full bg-white flex flex-col mx-3">
        <div className="px-4 py-3 border-b border-gray-200 text-center">
          <div className="text-lg font-semibold text-gray-800">
            Appointment Report
          </div>
          <div className="text-md text-gray-800">{getReportDateRange()}</div>
        </div>

        <div className="overflow-auto flex-1">
          <table className="w-full">
            <thead className="sticky top-0 bg-primary">
              <tr className="border-b border-gray-900">
                <th className="table-header-cell px-2 py-2 text-center text-sm font-medium text-white border-r">
                  Service
                </th>
                <th className="table-header-cell px-2 py-2 text-center text-sm font-medium text-white border-r">
                  Contact
                </th>
                <th className="table-header-cell px-2 py-2 text-center text-sm font-medium text-white border-r w-[13%]">
                  Timeslot
                </th>
                <th className="table-header-cell px-2 py-2 text-center text-sm font-medium text-white border-r">
                  Created At
                </th>
                <th className="table-header-cell px-2 py-2 text-center text-sm font-medium text-white border-r">
                  Is Checked In
                </th>
                <th className="table-header-cell px-2 py-2 text-center text-sm font-medium text-white border-r">
                  Check In Time
                </th>
                <th className="table-header-cell px-2 py-2 text-center text-sm font-medium text-white border-r">
                  Queue Number
                </th>
                <th className="table-header-cell px-2 py-2 text-center text-sm font-medium text-white border-r">
                  Is Canceled
                </th>
                <th className="table-header-cell px-2 py-2 text-center text-sm font-medium text-white">
                  Cancel Time
                </th>
              </tr>
            </thead>
            <tbody>
              {error && (
                <tr>
                  <td
                    colSpan={9}
                    className="px-4 py-8 text-center text-red-600 font-medium"
                  >
                    {error}
                  </td>
                </tr>
              )}

              {!error && !reportData && (
                <tr>
                  <td
                    colSpan={9}
                    className="px-4 py-8 text-center text-gray-500"
                  >
                    Select filters and click View Report
                  </td>
                </tr>
              )}

              {!error && reportData?.list?.length === 0 && (
                <tr>
                  <td
                    colSpan={9}
                    className="px-4 py-8 text-center text-gray-500"
                  >
                    No appointment records found
                  </td>
                </tr>
              )}

              {!error &&
                reportData?.list?.map((item: AppointmentReportItem, index) => (
                  <tr
                    key={index}
                    className="border-b border-gray-900 bg-white hover:bg-gray-50"
                  >
                    <td className="px-4 py-3 text-sm text-center border-r">
                      {item.serviceName}
                    </td>
                    <td className="px-4 py-3 text-sm text-center border-r">
                      {item.contact}
                    </td>
                    <td className="px-4 py-3 text-sm text-center border-r w-[13%]">
                      {/* {formatDateTime(item.timeslot)} */}
                      {getDateTimeString(item.timeslot)}
                    </td>
                    <td className="px-4 py-3 text-sm text-center border-r w-[13%]">
                      {/* {item.createdTimestamp ? new Date(item.createdTimestamp).toLocaleString() : "-"} */}
                      {/* {formatDateTime(item.createdTimestamp)} */}
                      {getDateTimeString(item.createdTimestamp)}
                    </td>
                    <td className="px-4 py-3 text-sm text-center border-r">
                      {item.isCheckedIn ? "Yes" : "No"}
                    </td>
                    <td className="px-4 py-3 text-sm text-center border-r w-[13%]">
                      {/* {item.checkInTimestamp ? new Date(item.checkInTimestamp).toLocaleString() : "-"} */}
                      {/* {formatDateTime(item.checkInTimestamp)} */}
                      {getDateTimeString(item.checkInTimestamp)}
                    </td>
                    <td className="px-4 py-3 text-sm text-center border-r">
                      {item.queueNumber ? item.queueNumber : "-"}
                    </td>
                    <td className="px-4 py-3 text-sm text-center border-r">
                      {item.isCanceled ? "Yes" : "No"}
                    </td>
                    <td className="px-4 py-3 text-sm text-center">
                      {/* {item.canceledTimestamp ? new Date(item.canceledTimestamp).toLocaleString() : "-"} */}
                      {/* {formatDateTime(item.canceledTimestamp)} */}
                      {getDateTimeString(item.canceledTimestamp)}
                    </td>
                  </tr>
                ))}
            </tbody>
          </table>
        </div>
      </div>
    </Allotment>
  );
};

export default AppointmentReport;
