import { useState } from "react";
import { useQuery, useQueryClient } from "@tanstack/react-query";
import { useOutletContext } from "react-router-dom";
import {
  fetchServiceListApi,
  DeleteServiceApi,
  EditServiceApi,
  createServiceApi,
} from "../../../api/configuration";
import { Pencil, Trash2 } from "lucide-react";
import DeleteModal from "../components/DeleteModal";
import EditModal, { FormField } from "../components/EditModal";
import AddModal, { FormField as AddFormField } from "../components/AddModal";
import { ServiceResponse } from "../../../types/Configuration";
import Pagination from "../components/pagination";
import { usePagination } from "../hooks/usePagination";

const SERVICE_NAME_LENGTH: number = 256;
const SERVICE_QUEUE_PREFIX_LENGTH: number = 4;
const SERVICE_QUEUE_NUMBERS_LENGTH: number = 4;

interface OutletContext {
  isAddModalOpen: boolean;
  setIsAddModalOpen: (open: boolean) => void;
}

const ServiceTable = () => {
  const queryClient = useQueryClient();
  const { isAddModalOpen, setIsAddModalOpen } =
    useOutletContext<OutletContext>();
  const [isDeleteOpen, setIsDeleteOpen] = useState(false);
  const [isEditOpen, setIsEditOpen] = useState(false);
  const [selectedService, setSelectedService] =
    useState<ServiceResponse | null>(null);

  const {
    data: services,
    isLoading,
    error,
  } = useQuery({
    queryKey: ["services"],
    queryFn: fetchServiceListApi,
  });

  const {
    currentPage,
    totalPages,
    paginatedData: paginatedServices,
    handlePageChange,
  } = usePagination({ data: services });

  const handleDeleteClick = (service: ServiceResponse) => {
    setSelectedService(service);
    setIsDeleteOpen(true);
  };

  const handleEditClick = (service: ServiceResponse) => {
    setSelectedService(service);
    setIsEditOpen(true);
  };

  const handleDeleteConfirm = async () => {
    if (!selectedService) return;
    await DeleteServiceApi(selectedService.guid);
    queryClient.invalidateQueries({ queryKey: ["services"] });
  };

  const handleEditConfirm = async (formData: Record<string, any>) => {
    if (!selectedService) return;

    await EditServiceApi(
      selectedService.guid,
      formData.name,
      formData.queuePrefix,
      formData.queueStartRange,
      formData.queueEndRange,
      formData.allowAppointments === true ||
        formData.allowAppointments === "true",
    );

    queryClient.invalidateQueries({ queryKey: ["services"] });
  };

  const handleAddConfirm = async (formData: Record<string, any>) => {
    await createServiceApi(
      formData.name,
      formData.queuePrefix,
      formData.queueStartRange,
      formData.queueEndRange,
      formData.allowAppointments === true ||
        formData.allowAppointments === "true",
    );

    queryClient.invalidateQueries({ queryKey: ["services"] });
  };

  const getEditFields = (): FormField[] => {
    if (!selectedService) return [];

    return [
      {
        name: "name",
        label: "Service Name",
        type: "text",
        value: selectedService.name,
        maxLength: SERVICE_NAME_LENGTH,
        required: true,
        placeholder: "Enter service name",
      },
      {
        name: "queuePrefix",
        label: "Queue Prefix",
        type: "text",
        value: selectedService.queuePrefix,
        maxLength: SERVICE_QUEUE_PREFIX_LENGTH,
        required: true,
        placeholder: "e.g., A, B, C",
      },
      {
        name: "queueStartRange",
        label: "Queue Start Range",
        type: "text",
        value: selectedService.queueStartRange,
        maxLength: SERVICE_QUEUE_NUMBERS_LENGTH,
        required: true,
        placeholder: "e.g., 1",
      },
      {
        name: "queueEndRange",
        label: "Queue End Range",
        type: "text",
        value: selectedService.queueEndRange,
        maxLength: SERVICE_QUEUE_NUMBERS_LENGTH,
        required: true,
        placeholder: "e.g., 999",
      },

      {
        name: "allowAppointments",
        label: "Allow Appointments",
        type: "select",
        value: String(selectedService.allowAppointments),
        required: true,
        options: [
          { label: "Yes", value: true },
          { label: "No", value: false },
        ],
       
      },
    ];
  };

  const getAddFields = (): AddFormField[] => {
    return [
      {
        name: "name",
        label: "Service Name",
        type: "text",
        required: true,
        maxLength: SERVICE_NAME_LENGTH,
        placeholder: "Enter service name",
        defaultValue: "",
      },
      {
        name: "queuePrefix",
        label: "Queue Prefix",
        type: 'text',
        required: true,
        maxLength: SERVICE_QUEUE_PREFIX_LENGTH,
        placeholder: "e.g., A, B, C",
        defaultValue: "",
      },
      {
        name: "queueStartRange",
        label: "Queue Start Range",
        type: "text",
        required: true,
        maxLength: SERVICE_QUEUE_NUMBERS_LENGTH,
        placeholder: "e.g., 1",
        defaultValue: "",
      },
      {
        name: "queueEndRange",
        label: "Queue End Range",
        type: "text",
        required: true,
        maxLength: SERVICE_QUEUE_NUMBERS_LENGTH,
        placeholder: "e.g., 999",
        defaultValue: "",
      },
      {
        name: "allowAppointments",
        label: "Allow Appointments",
        type: "select",
        required: true,
        options: [
          { label: "Yes", value: true },
          { label: "No", value: false },
        ],
        defaultValue: 'true'
        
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

      {!isLoading && !error && (!services || services.length === 0) && (
        <div className="flex items-center justify-center p-12">
          <div className="text-gray-500">No service points found</div>
        </div>
      )}

      {!isLoading && !error && services && services.length > 0 && (
        <>
          <div className="overflow-x-auto">
            <table className="w-full">
              <thead>
                <tr className="bg-primary border-b border-gray-200">
                  <th className="table-header-cell px-6 py-3 text-middle text-sm border-r border-gray-200">
                    Service Name
                  </th>
                  <th className="table-header-cell px-6 py-3 text-middle text-sm border-r border-gray-200">
                    Queue Prefix
                  </th>
                  <th className="table-header-cell px-6 py-3 text-middle text-sm border-r border-gray-200">
                    Start Range
                  </th>
                  <th className="table-header-cell px-6 py-3 text-middle text-sm border-r border-gray-200">
                    End Range
                  </th>
                  <th className="table-header-cell px-6 py-3 text-middle text-sm border-r border-gray-200">
                    Allow Appointments
                  </th>
                  <th className="table-header-cell px-2 py-3 text-middle text-sm border-r border-gray-200 w-20">
                    Actions
                  </th>
                </tr>
              </thead>
              <tbody>
                {paginatedServices.map((service, index) => (
                  <tr
                    key={service.guid || index}
                    className={`border-b border-gray-200 ${
                      index % 2 === 0 ? "bg-white" : "bg-gray-100"
                    } hover:bg-gray-100`}
                  >
                    <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                      {service.name}
                    </td>
                    <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                      {service.queuePrefix}
                    </td>
                    <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                      {service.queueStartRange}
                    </td>
                    <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                      {service.queueEndRange}
                    </td>
                    <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                      <span
                        className={`inline-flex items-center px-2 py-1 rounded text-xs font-medium ${
                          service.allowAppointments
                            ? "bg-green-100 text-green-700"
                            : "bg-gray-100 text-gray-700"
                        }`}
                      >
                        {service.allowAppointments ? "Yes" : "No"}
                      </span>
                    </td>
                    <td className="px-6 py-4">
                      <div className="p-0.5 flex items-center justify-center gap-x-0.5">
                        <button
                          onClick={() => handleEditClick(service)}
                          className="btn-icon btn-icon-edit cursor-pointer"
                          title="Edit"
                        >
                          <Pencil size={18} />
                        </button>
                        <button
                          onClick={() => handleDeleteClick(service)}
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
            totalItems={services.length}
            itemLabel="services"
            onPageChange={handlePageChange}
          />
        </>
      )}

      <DeleteModal
        isOpen={isDeleteOpen}
        onClose={() => setIsDeleteOpen(false)}
        itemName={selectedService?.name || ""}
        onConfirm={handleDeleteConfirm}
      />

      <EditModal
        isOpen={isEditOpen}
        onClose={() => setIsEditOpen(false)}
        title="Edit Service"
        fields={getEditFields()}
        onConfirm={handleEditConfirm}
      />

      <AddModal
        isOpen={isAddModalOpen}
        onClose={() => setIsAddModalOpen(false)}
        title="Add Service"
        fields={getAddFields()}
        onConfirm={handleAddConfirm}
      />
    </>
  );
};

export default ServiceTable;
