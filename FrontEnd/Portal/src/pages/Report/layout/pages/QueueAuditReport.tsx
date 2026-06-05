import { useState } from "react";
import { Allotment } from "allotment";
import "allotment/dist/style.css";
import DatePicker from "react-datepicker";
import "react-datepicker/dist/react-datepicker.css";
import {
  getDateOnlyString,
  GetQueueAuditExcelApi,
  GetQueueAuditReportApi,
  getDateTimeString,
} from "../../../../api/reportApi";
import { QueueAuditReportData } from "../../../../types/Report";
import { FaFileExcel } from "react-icons/fa";

const QueueAuditReport: React.FC = () => {
  const [startDate, setStartDate] = useState<Date>(new Date());
  const [endDate, setEndDate] = useState<Date>(new Date());

  // Report data states
  const [reportData, setReportData] = useState<QueueAuditReportData | null>(
    null,
  );
  const [loadingReport, setLoadingReport] = useState(false);
  const [loadingExcel, setLoadingExcel] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const handleSearch = async () => {
    setLoadingReport(true);

    setError(null);

    try {
      const data = await GetQueueAuditReportApi(startDate, endDate);
      setReportData(data);
    } catch (err) {
      console.error("Failed to fetch report:", err);
      setError("Failed to load report data");
    } finally {
      setLoadingReport(false);
    }
  };

  const handleExportExcel = async () => {
    setLoadingExcel(true);
    setError(null);

    try {
      await GetQueueAuditExcelApi(startDate, endDate);
    } catch (err) {
      console.error("Failed to export excel:", err);
      setError("Failed to export excel");
    } finally {
      setLoadingExcel(false);
    }
  };

  const getReportDateRange = (): string => {
    if (reportData == null) return "";

    return `From ${getDateOnlyString(new Date(reportData.startDate))} to ${getDateOnlyString(new Date(reportData.endDate))}`;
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
        </div>
        <div className="report-filter-container flex mb-6">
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
            Queue Audit Report
          </div>
          <div className="text-md text-gray-800">{getReportDateRange()}</div>
        </div>

        <div className="overflow-auto flex-1">
          <table className="w-full">
            <thead className="sticky top-0 bg-primary">
              <tr className="border-b border-gray-200">
                <th className="table-header-cell px-2 py-2 text-center text-sm font-medium text-white border-r border-gray-200">
                  Queue Number
                </th>
                <th className="table-header-cell px-2 py-2 text-center text-sm font-medium text-white border-r border-gray-200">
                  Remarks
                </th>
                <th className="table-header-cell px-2 py-2 text-center text-sm font-medium text-white border-r border-gray-200">
                  Action
                </th>
                <th className="table-header-cell px-2 py-2 text-center text-sm font-medium text-white border-r border-gray-200">
                  Timestamp
                </th>
                <th className="table-header-cell px-2 py-2 text-center text-sm font-medium text-white border-r border-gray-200">
                  Status
                </th>
                <th className="table-header-cell px-2 py-2 text-center text-sm font-medium text-white border-r border-gray-200">
                  Service
                </th>
                <th className="table-header-cell px-2 py-2 text-center text-sm font-medium text-white border-r border-gray-200">
                  User
                </th>
                <th className="table-header-cell px-2 py-2 text-center text-sm font-medium text-white border-r border-gray-200">
                  Service Point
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
                  {reportData.list.map((item) =>
                    item.journeys.map((journey, j) => (
                      <tr
                        key={`${item.queueNumber}-${j}`}
                        className={
                          j === item.journeys.length - 1
                            ? "border-b-2 border-gray-400"
                            : ""
                        }
                      >
                        {j === 0 && (
                          <>
                            <td
                              className="px-4 py-3 text-sm text-gray-900 text-center border-r border-gray-200 bg-gray-50"
                              rowSpan={item.journeys.length}
                            >
                              {item.queueNumber}
                            </td>
                            <td
                              className="px-4 py-3 text-sm text-gray-900 text-center border-r border-gray-200 bg-gray-50"
                              rowSpan={item.journeys.length}
                            >
                              {item.remarks}
                            </td>
                          </>
                        )}
                        <td className="px-4 py-3 text-sm text-gray-900 text-center border-r border-gray-200">
                          {journey.action}
                        </td>
                        <td className="px-4 py-3 text-sm text-gray-900 text-center border-r border-gray-200">
                          {/* {new Date(journey.timestamp).toLocaleString()} */}
                          {getDateTimeString(journey.timestamp)}
                        </td>
                        <td className="px-4 py-3 text-sm text-gray-900 text-center border-r border-gray-200">
                          {journey.status}
                        </td>
                        <td className="px-4 py-3 text-sm text-gray-900 text-center border-r border-gray-200">
                          {journey.service}
                        </td>
                        <td className="px-4 py-3 text-sm text-gray-900 text-center border-r border-gray-200">
                          {journey.user}
                        </td>
                        <td className="px-4 py-3 text-sm text-gray-900 text-center border-r border-gray-200">
                          {journey.servicePoint}
                        </td>
                      </tr>
                    )),
                  )}
                </>
              )}
            </tbody>
          </table>
        </div>
      </div>
    </Allotment>
  );
};

export default QueueAuditReport;
