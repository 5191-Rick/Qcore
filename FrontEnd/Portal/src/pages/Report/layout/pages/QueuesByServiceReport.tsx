import { useState } from "react";
import { useQuery } from "@tanstack/react-query";
import { Allotment } from "allotment";
import "allotment/dist/style.css";
import DatePicker from "react-datepicker";
import "react-datepicker/dist/react-datepicker.css";
import {
  fetchServicesTypeApi,
  getDateOnlyString,
  GetExcelByServiceServingTimeApi,
  GetExcelByServiceWaitingTimeApi,
  GetQueueReportByServiceServingTimeApi,
  GetQueueReportByServiceWaitingTimeApi,
} from "../../../../api/reportApi";
import {
  QueueReportByServiceReport,
  ReportType,
} from "../../../../types/Report";
import { FaFileExcel } from "react-icons/fa";
//import Select, { components, MultiValue } from "react-select";
import Select, { components } from "react-select";

type ServiceOption = {
  value: string;
  label: string;
};

const QueuesByServiceReport: React.FC = () => {
  const [startDate, setStartDate] = useState<Date>(new Date());
  const [endDate, setEndDate] = useState<Date>(new Date());
  const [reportType, setReportType] = useState<ReportType>(
    ReportType.WaitingTime,
  );
  const [selectedServices, setSelectedServices] = useState<string[]>([]);

  // Report data states
  const [reportData, setReportData] =
    useState<QueueReportByServiceReport | null>(null);
  const [loadingReport, setLoadingReport] = useState(false);
  const [loadingExcel, setLoadingExcel] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const {
    data: services = [],
    isLoading: loadingServices,
    error: serviceError,
  } = useQuery({
    queryKey: ["services"],
    queryFn: fetchServicesTypeApi,
    staleTime: 60 * 60 * 1000,
    refetchOnWindowFocus: false,
  });

  const onReportTypeChanged = (e: any) => {
    const { value } = e.target;

    setReportType(value);
  };

  /* const handleServiceToggle = (serviceGuid: string) => {
    setSelectedServices((prev) =>
      prev.includes(serviceGuid)
        ? prev.filter((guid) => guid !== serviceGuid)
        : [...prev, serviceGuid]
    );
  }; */

  const handleSearch = async () => {
    if (selectedServices.length === 0) {
      alert("Please select at least one service.");
      return;
    }

    setLoadingReport(true);
    setError(null);

    try {
      if (reportType == ReportType.WaitingTime) {
        const data = await GetQueueReportByServiceWaitingTimeApi(
          startDate,
          endDate,
          selectedServices,
        );
        setReportData(data);
      } else if (reportType == ReportType.ServingTime) {
        const data = await GetQueueReportByServiceServingTimeApi(
          startDate,
          endDate,
          selectedServices,
        );
        setReportData(data);
      }
    } catch (err) {
      console.error("Failed to fetch report:", err);
      setError("Failed to load report data");
    } finally {
      setLoadingReport(false);
    }
  };

  const handleExportExcel = async () => {
    if (selectedServices.length === 0) {
      alert("Please select at least one service.");
      return;
    }

    setLoadingExcel(true);
    setError(null);

    try {
      if (reportType == ReportType.WaitingTime) {
        await GetExcelByServiceWaitingTimeApi(
          startDate,
          endDate,
          selectedServices,
        );
      } else if (reportType == ReportType.ServingTime) {
        await GetExcelByServiceServingTimeApi(
          startDate,
          endDate,
          selectedServices,
        );
      }
    } catch (err) {
      console.error("Failed to export excel:", err);
      setError("Failed to export excel");
    } finally {
      setLoadingExcel(false);
    }
  };

  const formatNumber = (num: Number) => {
    return num.toString();
  };

  const getReportType = (): string => {
    if (reportData == null) return "";

    switch (reportData.reportType) {
      case ReportType.WaitingTime:
        return "(Waiting Time)";
      case ReportType.ServingTime:
        return "(Serving Time)";
      default:
        return "(Unknown Report Type)";
    }
  };

  const getReportDateRange = (): string => {
    if (reportData == null) return "";

    return `From ${getDateOnlyString(new Date(reportData.startDate))} to ${getDateOnlyString(new Date(reportData.endDate))}`;
  };

  const getReportFilter = (): string => {
    if (reportData == null) return "";

    return `Services: ${reportData.filteredServices}`;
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
      setSelectedServices([]);
      return;
    }
    const values = selectedOptions.map((opt) => opt.value);
    if (values.includes("ALL")) {
      if (selectedServices.length === services.length) {
        // unselect all
        setSelectedServices([]);
      } else {
        // select all
        setSelectedServices(services.map((s) => s.guid));
      }
    } else {
      setSelectedServices(values);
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
    <Allotment vertical={true} minSize={200} defaultSizes={[150, 300]}>
      <div className="h-full p-3 mt-5 bg-white overflow-auto">
        <div className="report-filter-container flex mb-4">
          {/* Date Range */}
          <div className="ml-15 w-1 flex-auto">
            <label className="block text-md font-medium text-gray-700 mb-2">
              Date Range
            </label>
            <div className="flex gap-4 items-center">
              <div>
                <label className="block text-xs text-gray-600 mb-1">
                  Start Date
                </label>
                <DatePicker
                  selected={startDate}
                  onChange={(date: Date | null) => date && setStartDate(date)}
                  selectsStart
                  startDate={startDate}
                  endDate={endDate}
                  maxDate={new Date()}
                  dateFormat="yyyy-MM-dd"
                  className="border border-gray-300 rounded px-3 py-2 text-sm"
                  popperPlacement="right"
                />
              </div>
              <div>
                <label className="block text-sm text-gray-600 mb-1">
                  End Date
                </label>
                <DatePicker
                  selected={endDate}
                  onChange={(date: Date | null) => date && setEndDate(date)}
                  selectsEnd
                  startDate={startDate}
                  endDate={endDate}
                  minDate={startDate}
                  maxDate={new Date()}
                  dateFormat="yyyy-MM-dd"
                  className="border border-gray-300 rounded px-3 py-2 text-sm"
                  popperPlacement="right"
                />
              </div>
            </div>
          </div>

          {/* Services Checkbox */}
          <div className="mr-15 w-1 flex-auto">
            <label className="block text-md font-medium text-gray-700 mb-2">
              Services
            </label>
            <label className="block text-sm text-gray-600 mb-1">
              Filter Services
            </label>
            <Select
              isMulti
              isLoading={loadingServices}
              isDisabled={!!serviceError}
              options={options}
              value={options.filter((opt) =>
                selectedServices.includes(opt.value),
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
              placeholder={
                serviceError
                  ? "Unable to load services"
                  : loadingServices
                    ? "Loading services..."
                    : "Select services..."
              }
              menuPortalTarget={document.body}
              menuPosition="fixed"
              styles={{
                menuPortal: (base) => ({ ...base, zIndex: 9999 }),
              }}
            />
            {/* {loadingServices ? (
               <p className="text-sm text-gray-500">Loading service points...</p>
            ) : serviceError ? (
              <p className="text-sm text-red-600">Failed to load service points</p>
            ) : (
              <div className="flex flex-wrap gap-3">
                {services.map((service) => (
                  <label
                    key={service.guid}
                    className="flex items-center space-x-2 cursor-pointer hover:bg-blue-50 px-3 py-2 rounded border-1 border-blue-900  transition-colors"
                  >
                    <input
                      type="checkbox"
                      checked={selectedServices.includes(service.guid)}
                      onChange={() => handleServiceToggle(service.guid)}
                      className="rounded border-gray-300 text-blue-600 focus:ring-blue-500 cursor-pointer"
                    />
                    <span className="text-sm text-gray-700 whitespace-nowrap">{service.name}</span>
                  </label>
                ))}
              </div>
            )} */}
          </div>
        </div>
        <div className="report-filter-container flex mb-6">
          <div className="ml-15 w-1 flex-auto">
            <label className="block text-md font-medium text-gray-700 mb-2">
              Report Type
            </label>
            <div>
              <label className="text-sm text-gray-600 mb-1 mx-2 cursor-pointer">
                <input
                  type="radio"
                  name="Waiting_Type"
                  value={ReportType.WaitingTime}
                  checked={reportType == ReportType.WaitingTime}
                  radioGroup="report_type"
                  onChange={onReportTypeChanged}
                  className="cursor-pointer"
                />
                <span className="mx-2">Waiting Time</span>
              </label>
              <label className="text-sm text-gray-600 mb-1 mx-2 cursor-pointer">
                <input
                  type="radio"
                  name="Serving_Type"
                  value={ReportType.ServingTime}
                  checked={reportType == ReportType.ServingTime}
                  radioGroup="report_type"
                  onChange={onReportTypeChanged}
                  className="cursor-pointer"
                />
                <span className="mx-2">Serving Time</span>
              </label>
            </div>
          </div>
          <div className="mx-15 flex items-center justify-end gap-3">
            <button
              onClick={handleSearch}
              disabled={loadingReport}
              className="px-8 py-2 bg-primary text-white text-sm rounded hover:bg-blue-950 disabled:bg-gray-300 disabled:cursor-not-allowed cursor-pointer transition-colors"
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
            Report by Service {getReportType()}
          </div>
          <div className="text-md text-gray-800">{getReportDateRange()}</div>
          <div className="text-md text-gray-800">{getReportFilter()}</div>
        </div>

        <div className="overflow-auto flex-1">
          <table className="w-full">
            <thead className="sticky top-0 bg-primary">
              <tr className="border-b border-gray-200">
                <th className="table-header-cell px-2 py-2 text-center text-sm font-medium text-white border-r border-gray-200">
                  Service
                </th>
                <th className="table-header-cell px-2 py-2 text-center text-sm font-medium text-white border-r border-gray-200">
                  &lt; 10 mins
                </th>
                <th className="table-header-cell px-2 py-2 text-center text-sm font-medium text-white border-r border-gray-200">
                  10-20 mins
                </th>
                <th className="table-header-cell px-2 py-2 text-center text-sm font-medium text-white border-r border-gray-200">
                  20-30 mins
                </th>
                <th className="table-header-cell px-2 py-2 text-center text-sm font-medium text-white border-r border-gray-200">
                  30-40 mins
                </th>
                <th className="table-header-cell px-2 py-2 text-center text-sm font-medium text-white border-r border-gray-200">
                  40-50 mins
                </th>
                <th className="table-header-cell px-2 py-2 text-center text-sm font-medium text-white border-r border-gray-200">
                  50-60 mins
                </th>
                <th className="table-header-cell px-2 py-2 text-center text-sm font-medium text-white border-r border-gray-200">
                  &gt; 60 mins
                </th>
                <th className="table-header-cell px-2 py-2 text-center text-sm font-medium text-white border-r border-gray-200">
                  Count
                </th>
                <th className="table-header-cell px-2 py-2 text-center text-sm font-medium text-white border-r border-gray-200">
                  Avg Time
                </th>
                <th className="table-header-cell px-2 py-2 text-center text-sm font-medium text-white border-r border-gray-200">
                  Min Time
                </th>
                <th className="table-header-cell px-2 py-2 text-center text-sm font-medium text-white">
                  Max Time
                </th>
              </tr>
            </thead>
            <tbody>
              {/* Error state */}
              {error && (
                <tr>
                  <td
                    colSpan={12}
                    className="px-4 py-8 text-center text-red-600 font-medium"
                  >
                    {error}
                  </td>
                </tr>
              )}

              {!error && !reportData && (
                <tr>
                  <td
                    colSpan={12}
                    className="px-4 py-8 text-center text-gray-500"
                  >
                    Select filters and click Search to view report
                  </td>
                </tr>
              )}

              {/* Report data */}
              {!error && reportData && (
                <>
                  {reportData.list.map((item, index) => (
                    <tr
                      key={index}
                      className="border-b border-gray-200 bg-white hover:bg-gray-50"
                    >
                      <td className="px-4 py-3 text-sm text-gray-900 text-center border-r border-gray-200">
                        {item.serviceName}
                      </td>
                      <td className="px-4 py-3 text-sm text-gray-900 text-center border-r border-gray-200">
                        {formatNumber(item.lessThanTenMinsCount)}
                      </td>
                      <td className="px-4 py-3 text-sm text-gray-900 text-center border-r border-gray-200">
                        {formatNumber(item.tenToTwentyMinsCount)}
                      </td>
                      <td className="px-4 py-3 text-sm text-gray-900 text-center border-r border-gray-200">
                        {formatNumber(item.twentyToThirtyMinsCount)}
                      </td>
                      <td className="px-4 py-3 text-sm text-gray-900 text-center border-r border-gray-200">
                        {formatNumber(item.thirtyToFortyMinsCount)}
                      </td>
                      <td className="px-4 py-3 text-sm text-gray-900 text-center border-r border-gray-200">
                        {formatNumber(item.fortyToFiftyMinsCount)}
                      </td>
                      <td className="px-4 py-3 text-sm text-gray-900 text-center border-r border-gray-200">
                        {formatNumber(item.fiftyToSixtyMinsCount)}
                      </td>
                      <td className="px-4 py-3 text-sm text-gray-900 text-center border-r border-gray-200">
                        {formatNumber(item.moreThanSixtyMinsCount)}
                      </td>
                      <td className="px-4 py-3 text-sm text-gray-900 text-center border-r border-gray-200">
                        {formatNumber(item.count)}
                      </td>
                      <td className="px-4 py-3 text-sm text-gray-900 text-center border-r border-gray-200">
                        {formatNumber(item.avgTime)}
                      </td>
                      <td className="px-4 py-3 text-sm text-gray-900 text-center border-r border-gray-200">
                        {formatNumber(item.minTime)}
                      </td>
                      <td className="px-4 py-3 text-sm text-gray-900 text-center">
                        {formatNumber(item.maxTime)}
                      </td>
                    </tr>
                  ))}
                  <tr className="border-t-2 border-gray-400 bg-gray-50 font-semibold">
                    <td className="px-4 py-3 text-sm text-gray-900 text-center border-r border-gray-200">
                      Total
                    </td>
                    <td className="px-4 py-3 text-sm text-gray-900 text-center border-r border-gray-200">
                      {formatNumber(reportData.lessThanTenMinsTotalCount) +
                        " (" +
                        reportData.lessThanTenMinsPercent +
                        "%)"}
                    </td>
                    <td className="px-4 py-3 text-sm text-gray-900 text-center border-r border-gray-200">
                      {formatNumber(reportData.tenToTwentyMinsTotalCount) +
                        " (" +
                        reportData.tenToTwentyMinsPercent +
                        "%)"}
                    </td>
                    <td className="px-4 py-3 text-sm text-gray-900 text-center border-r border-gray-200">
                      {formatNumber(reportData.twentyToThirtyMinsTotalCount) +
                        " (" +
                        reportData.twentyToThirtyMinsPercent +
                        "%)"}
                    </td>
                    <td className="px-4 py-3 text-sm text-gray-900 text-center border-r border-gray-200">
                      {formatNumber(reportData.thirtyToFortyMinsTotalCount) +
                        " (" +
                        reportData.thirtyToFortyMinsPercent +
                        "%)"}
                    </td>
                    <td className="px-4 py-3 text-sm text-gray-900 text-center border-r border-gray-200">
                      {formatNumber(reportData.fortyToFiftyMinsTotalCount) +
                        " (" +
                        reportData.fortyToFiftyMinsPercent +
                        "%)"}
                    </td>
                    <td className="px-4 py-3 text-sm text-gray-900 text-center border-r border-gray-200">
                      {formatNumber(reportData.fiftyToSixtyMinsTotalCount) +
                        " (" +
                        reportData.fiftyToSixtyMinsPercent +
                        "%)"}
                    </td>
                    <td className="px-4 py-3 text-sm text-gray-900 text-center border-r border-gray-200">
                      {formatNumber(reportData.moreThanSixtyMinsTotalCount) +
                        " (" +
                        reportData.moreThanSixtyMinsPercent +
                        "%)"}
                    </td>
                    <td className="px-4 py-3 text-sm text-gray-900 text-center border-r border-gray-200">
                      {formatNumber(reportData.totalCount)}
                    </td>
                  </tr>
                </>
              )}
            </tbody>
          </table>
        </div>
      </div>
    </Allotment>
  );
};

export default QueuesByServiceReport;
