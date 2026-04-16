import { useState } from "react";
import { useQuery, useQueryClient } from "@tanstack/react-query";
import { useOutletContext } from "react-router-dom";
import {
  fetchServiceListApi,
  fetchServicePointListApi,
  DeleteServicePointApi,
  EditServicePointApi,
  createServicePointApi,
} from "../../../api/configuration";
import { Pencil, Trash2 } from "lucide-react";
import DeleteModal from "../components/DeleteModal";
import EditModal, { FormField } from "../components/EditModal";
import AddModal, { FormField as AddFormField } from "../components/AddModal";
import { ServicePoint } from "../../../types/Queue";
import Pagination from "../components/pagination";
import { usePagination } from "../hooks/usePagination";

interface OutletContext {
  isAddModalOpen: boolean;
  setIsAddModalOpen: (open: boolean) => void;
}

const SERVICEPOINT_NAME_LENGTH: number = 256;

const ServicePointTable = () => {
  const queryClient = useQueryClient();
  const { isAddModalOpen, setIsAddModalOpen } =
    useOutletContext<OutletContext>();
  const [isDeleteOpen, setIsDeleteOpen] = useState(false);
  const [isEditOpen, setIsEditOpen] = useState(false);
  const [selectedServicePoint, setSelectedServicePoint] =
    useState<ServicePoint | null>(null);

  const {
    data: servicePoints,
    isLoading,
    error,
  } = useQuery({
    queryKey: ["servicePoints"],
    queryFn: fetchServicePointListApi,
  });

  const {
    currentPage,
    totalPages,
    paginatedData: paginatedServicePoints,
    handlePageChange,
  } = usePagination({ data: servicePoints });

  const { data: availableServices } = useQuery({
    queryKey: ["servicesType"],
    queryFn: fetchServiceListApi,
  });

  const handleDeleteClick = (servicePoint: ServicePoint) => {
    setSelectedServicePoint(servicePoint);
    setIsDeleteOpen(true);
  };

  const handleEditClick = (servicePoint: ServicePoint) => {
    setSelectedServicePoint(servicePoint);
    setIsEditOpen(true);
  };

  const handleDeleteConfirm = async () => {
    if (!selectedServicePoint) return;
    await DeleteServicePointApi(selectedServicePoint.guid);
    queryClient.invalidateQueries({ queryKey: ["servicePoints"] });
  };

  const handleEditConfirm = async (formData: Record<string, any>) => {
    if (!selectedServicePoint) return;

    await EditServicePointApi(
      selectedServicePoint.guid,
      formData.name,
      formData.mappedServicesList,
    );

    queryClient.invalidateQueries({ queryKey: ["servicePoints"] });
  };

  const handleAddConfirm = async (formData: Record<string, any>) => {
    await createServicePointApi(formData.name, formData.mappedServicesList);

    queryClient.invalidateQueries({ queryKey: ["servicePoints"] });
  };

  const getEditFields = (): FormField[] => {
    if (!selectedServicePoint) return [];

    const mappedServicesArray = Array.isArray(
      selectedServicePoint.mappedServices,
    )
      ? selectedServicePoint.mappedServices
      : selectedServicePoint.mappedServices
        ? [selectedServicePoint.mappedServices]
        : [];

    const mappedServicesList = mappedServicesArray.map((service) => ({
      guid: service.guid || "",
      priority: service.priority,
    }));

    return [
      {
        name: "name",
        label: "Service Point Name",
        type: "text",
        value: selectedServicePoint.name,
        maxLength: SERVICEPOINT_NAME_LENGTH,
        required: true,
        placeholder: "Enter service point name",
      },
      {
        name: "mappedServicesList",
        label: "Mapped Services",
        type: "text",
        value: mappedServicesList,
        required: true,
        renderCustom: (value, onChange, disabled) => {
          const selectedServices = Array.isArray(value) ? value : [];

          return (
            <div className="space-y-3">
              <p className="text-sm text-gray-600 mb-2">Services</p>
              {availableServices?.map((availableService) => {
                const selectedService = selectedServices.find(
                  (s: any) => s.guid === availableService.guid,
                );
                const isChecked = !!selectedService;
                const priority = selectedService?.priority ?? 1;

                return (
                  <div
                    key={availableService.guid}
                    className="flex items-center gap-3 p-3 border border-gray-200 rounded-md bg-gray-50 cursor-pointer"
                  >
                    <div className="flex items-center flex-1">
                      <input
                        type="checkbox"
                        id={`service-${availableService.guid}`}
                        checked={isChecked}
                        onChange={(e) => {
                          if (e.target.checked) {
                            onChange([
                              ...selectedServices,
                              { guid: availableService.guid, priority: 1 },
                            ]);
                          } else {
                            onChange(
                              selectedServices.filter(
                                (s: any) => s.guid !== availableService.guid,
                              ),
                            );
                          }
                        }}
                        disabled={disabled}
                        className="w-4 h-4 text-blue-600 border-gray-300 rounded focus:ring-blue-500 cursor-pointer"
                      />
                      <label
                        htmlFor={`service-${availableService.guid}`}
                        className="ml-3 text-sm text-gray-800 cursor-pointer"
                      >
                        {availableService.name}
                      </label>
                    </div>

                    {isChecked && (
                      <div className="flex items-center gap-2">
                        <label className="text-xs text-gray-600 whitespace-nowrap">
                          Priority
                        </label>
                        <input
                          type="text"
                          inputMode="numeric"
                          pattern="[0-9]*"
                          value={priority}
                          onChange={(e) => {
                            const value = e.target.value.replace(/[^0-9]/g, "");
                            const newServices = selectedServices.map(
                              (s: any) =>
                                s.guid === availableService.guid
                                  ? {
                                      ...s,
                                      priority:
                                        value === "" ? "" : Number(value),
                                    }
                                  : s,
                            );
                            onChange(newServices);
                          }}
                          onBlur={(e) => {
                            if (e.target.value === "") {
                              const newServices = selectedServices.map(
                                (s: any) =>
                                  s.guid === availableService.guid
                                    ? { ...s, priority: 1 }
                                    : s,
                              );
                              onChange(newServices);
                            }
                          }}
                          disabled={disabled}
                          className="w-20 px-2 py-1 text-sm border border-gray-300 rounded focus:outline-none focus:ring-2 focus:ring-blue-500 [appearance:textfield] [&::-webkit-outer-spin-button]:appearance-none [&::-webkit-inner-spin-button]:appearance-none"
                        />
                      </div>
                    )}
                  </div>
                );
              })}

              {!availableServices || availableServices.length === 0 ? (
                <p className="text-sm text-gray-400 italic">
                  No services available
                </p>
              ) : null}
            </div>
          );
        },
      },
    ];
  };

  const getAddFields = (): AddFormField[] => {
    return [
      {
        name: "name",
        label: "Service Point Name",
        type: "text",
        required: true,
        maxLength: SERVICEPOINT_NAME_LENGTH,
        placeholder: "Enter service point name",
        defaultValue: "",
      },
      {
        name: "mappedServicesList",
        label: "Mapped Services",
        type: "text",
        required: true,
        defaultValue: [],
        renderCustom: (value, onChange, disabled) => {
          const selectedServices = Array.isArray(value) ? value : [];

          return (
            <div className="space-y-3">
              <p className="text-sm text-gray-600 mb-2">Services</p>
              {availableServices?.map((availableService) => {
                const selectedService = selectedServices.find(
                  (s: any) => s.guid === availableService.guid,
                );
                const isChecked = !!selectedService;
                const priority = selectedService?.priority ?? 1;

                return (
                  <div
                    key={availableService.guid}
                    className="flex items-center gap-3 p-3 border border-gray-200 rounded-md bg-gray-50 cursor-pointer"
                  >
                    <div className="flex items-center flex-1">
                      <input
                        type="checkbox"
                        id={`add-service-${availableService.guid}`}
                        checked={isChecked}
                        onChange={(e) => {
                          if (e.target.checked) {
                            onChange([
                              ...selectedServices,
                              { guid: availableService.guid, priority: 0 },
                            ]);
                          } else {
                            onChange(
                              selectedServices.filter(
                                (s: any) => s.guid !== availableService.guid,
                              ),
                            );
                          }
                        }}
                        disabled={disabled}
                        className="w-4 h-4 text-blue-600 border-gray-300 rounded focus:ring-blue-500 cursor-pointer"
                      />
                      <label
                        htmlFor={`add-service-${availableService.guid}`}
                        className="ml-3 text-sm text-gray-800 cursor-pointer"
                      >
                        {availableService.name}
                      </label>
                    </div>

                    {isChecked && (
                      <div className="flex items-center gap-2">
                        <label className="text-xs text-gray-600 whitespace-nowrap">
                          Priority
                        </label>
                        <input
                          type="text"
                          inputMode="numeric"
                          pattern="[0-9]*"
                          value={priority}
                          onChange={(e) => {
                            const value = e.target.value.replace(/[^0-9]/g, "");
                            const newServices = selectedServices.map(
                              (s: any) =>
                                s.guid === availableService.guid
                                  ? {
                                      ...s,
                                      priority:
                                        value === "" ? "" : Number(value),
                                    }
                                  : s,
                            );
                            onChange(newServices);
                          }}
                          onBlur={(e) => {
                            if (e.target.value === "") {
                              const newServices = selectedServices.map(
                                (s: any) =>
                                  s.guid === availableService.guid
                                    ? { ...s, priority: 1 }
                                    : s,
                              );
                              onChange(newServices);
                            }
                          }}
                          disabled={disabled}
                          className="w-20 px-2 py-1 text-sm border border-gray-300 rounded focus:outline-none focus:ring-2 focus:ring-blue-500 [appearance:textfield] [&::-webkit-outer-spin-button]:appearance-none [&::-webkit-inner-spin-button]:appearance-none"
                        />
                      </div>
                    )}
                  </div>
                );
              })}

              {!availableServices || availableServices.length === 0 ? (
                <p className="text-sm text-gray-400 italic">
                  No services available
                </p>
              ) : null}
            </div>
          );
        },
      },
    ];
  };

  return (
    <>
      {isLoading && (
        <div className="flex items-center justify-center p-12">
          <div className="text-gray-500">Loading service points...</div>
        </div>
      )}

      {error && (
        <div className="flex items-center justify-center p-12">
          <div className="text-red-500">
            Error loading service points: {error.message}
          </div>
        </div>
      )}

      {!isLoading &&
        !error &&
        (!servicePoints || servicePoints.length === 0) && (
          <div className="flex items-center justify-center p-12">
            <div className="text-gray-500">No service points found</div>
          </div>
        )}

      {!isLoading && !error && servicePoints && servicePoints.length > 0 && (
        <>
          <div className="overflow-x-auto">
            <table className="w-full">
              <thead>
                <tr className="bg-primary border-b border-gray-200">
                  <th className="table-header-cell px-6 py-3 text-middle text-sm border-r border-gray-200">
                    Service Point Name
                  </th>
                  <th className="table-header-cell px-6 py-3 text-middle text-sm border-r border-gray-200">
                    Services
                  </th>
                  <th className="table-header-cell px-2 py-3 text-middle text-sm border-r border-gray-200 w-20">
                    Actions
                  </th>
                </tr>
              </thead>
              <tbody>
                {paginatedServicePoints.map((servicePoint, index) => (
                  <tr
                    key={servicePoint.guid || index}
                    className={`border-b border-gray-200 ${
                      index % 2 === 0 ? "bg-white" : "bg-gray-100"
                    } hover:bg-gray-100`}
                  >
                    <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                      {servicePoint.name}
                    </td>
                    <td className="px-6 py-4 border-r border-gray-200">
                      {servicePoint.mappedServices ? (
                        <div className="flex items-center gap-3 text-sm min-h-[32px]">
                          {(Array.isArray(servicePoint.mappedServices)
                            ? servicePoint.mappedServices
                            : [servicePoint.mappedServices]
                          ).map((service, idx, arr) => (
                            <div
                              key={idx}
                              className="flex items-center gap-3 text-sm"
                            >
                              <span className="text-gray-800">
                                {service.name}
                              </span>
                              <span className="inline-flex items-center px-2 py-1 rounded bg-blue-100 text-blue-700 text-xs font-medium">
                                Priority: {service.priority}
                              </span>

                              {idx < arr.length - 1 && (
                                <span className="mx-2 text-gray-400">,</span>
                              )}
                            </div>
                          ))}
                        </div>
                      ) : (
                        <span className="text-gray-400 text-sm">
                          No services mapped
                        </span>
                      )}
                    </td>
                    <td className="px-6 py-4">
                      <div className="p-0.5 flex items-center justify-center gap-x-0.5 ">
                        <button
                          onClick={() => handleEditClick(servicePoint)}
                          className="btn-icon btn-icon-edit cursor-pointer"
                          title="Edit"
                        >
                          <Pencil size={18} />
                        </button>
                        <button
                          onClick={() => handleDeleteClick(servicePoint)}
                          className="btn-icon btn-icon-edit cursor-pointer"
                          title="Delete"
                        >
                          <Trash2 size={18} />
                        </button>
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>

          <Pagination
            currentPage={currentPage}
            totalPages={totalPages}
            totalItems={servicePoints.length}
            itemLabel="services"
            onPageChange={handlePageChange}
          />
        </>
      )}

      <DeleteModal
        isOpen={isDeleteOpen}
        onClose={() => setIsDeleteOpen(false)}
        itemName={selectedServicePoint?.name || ""}
        onConfirm={handleDeleteConfirm}
      />

      <EditModal
        isOpen={isEditOpen}
        onClose={() => setIsEditOpen(false)}
        title="Edit Service Point"
        fields={getEditFields()}
        onConfirm={handleEditConfirm}
      />

      <AddModal
        isOpen={isAddModalOpen}
        onClose={() => setIsAddModalOpen(false)}
        title="Add Service Point"
        fields={getAddFields()}
        onConfirm={handleAddConfirm}
      />
    </>
  );
};

export default ServicePointTable;
