import { useState } from "react";
import { useQuery, useQueryClient } from "@tanstack/react-query";
import { useOutletContext } from "react-router-dom";
import {
  fetchServiceListApi,
  fetchKioskListApi,
  deleteKioskApi,
  editKioskApi,
  createKioskApi,
  assignVideoKiosk,
  assignImagesKiosk,
  clearKioskMedia,
} from "../../../api/configuration";
import { Pencil, Trash2 } from "lucide-react";
import DeleteModal from "../components/DeleteModal";
import EditModal, { FormField } from "../components/EditModal";
import AddModal, { FormField as AddFormField } from "../components/AddModal";
import { KioskResponse } from "../../../types/Configuration";
import Pagination from "../components/pagination";
import { usePagination } from "../hooks/usePagination";

interface OutletContext {
  isAddModalOpen: boolean;
  setIsAddModalOpen: (open: boolean) => void;
}

const KIOSK_NAME_LENGTH: number = 256;
const KIOSK_CODE_LENGTH: number = 64;

const KioskTable = () => {
  const queryClient = useQueryClient();
  const { isAddModalOpen, setIsAddModalOpen } =
    useOutletContext<OutletContext>();
  const [isDeleteOpen, setIsDeleteOpen] = useState(false);
  const [isEditOpen, setIsEditOpen] = useState(false);
  const [selectedKiosk, setSelectedKiosk] = useState<KioskResponse | null>(
    null,
  );

  const {
    data: kiosks,
    isLoading,
    error,
  } = useQuery({
    queryKey: ["kiosks"],
    queryFn: fetchKioskListApi,
  });

  const { data: availableServices } = useQuery({
    queryKey: ["servicesType"],
    queryFn: fetchServiceListApi,
  });

  // const { data: videoList } = useQuery({
  //   queryKey: ["videoList"],
  //   queryFn: getVideoList,
  // });

  // const { data: imagesList } = useQuery({
  //   queryKey: ["imagesList"],
  //   queryFn: getImagesList,
  // });

  const {
    currentPage,
    totalPages,
    paginatedData: paginatedKiosks,
    handlePageChange,
  } = usePagination({ data: kiosks });

  const handleDeleteClick = (kiosk: KioskResponse) => {
    setSelectedKiosk(kiosk);
    setIsDeleteOpen(true);
  };

  const handleEditClick = (kiosk: KioskResponse) => {
    setSelectedKiosk(kiosk);
    setIsEditOpen(true);
  };

  const handleDeleteConfirm = async () => {
    if (!selectedKiosk) return;
    await clearKioskMedia(selectedKiosk.guid);
    await deleteKioskApi(selectedKiosk.guid);
    queryClient.invalidateQueries({ queryKey: ["kiosks"] });
  };

  const handleEditConfirm = async (formData: Record<string, any>) => {
    if (!selectedKiosk) return;

  const media: {type: "images" | "videos" | null; guids: string[] } =
      formData.mappedMediaList ?? { type: null, guids: [] };

    // Convert boolean string values to actual booleans
    const isEKiosk = formData.isEKiosk === 'true' || formData.isEKiosk === true;
    const shouldVerifyViaIpAddress = formData.shouldVerifyViaIpAddress === 'true' ||
      formData.shouldVerifyViaIpAddress === true;

    console.log('EDIT FORM DATA:', formData);
    await editKioskApi({
      guid: selectedKiosk.guid,
      name: formData.name,
      mappedServicesGuidList: formData.mappedServicesGuidList || [],
      code: formData.code,
      isEKiosk: isEKiosk,
      ipAddress: formData.ipAddress || '', // add
      shouldVerifyViaIpAddress: shouldVerifyViaIpAddress  //add
    });

      if (media.type === "videos" && media.guids.length > 0) {
            await assignVideoKiosk(selectedKiosk.guid, media.guids[0]);
          } else if (media.type === "images" && media.guids.length > 0) {
            await assignImagesKiosk(selectedKiosk.guid, media.guids);
          } else {
            await clearKioskMedia(selectedKiosk.guid);
          }
    queryClient.invalidateQueries({ queryKey: ["kiosks"] });
  };

  const handleAddConfirm = async (formData: Record<string, any>) => {
    // Convert boolean string values to actual booleans
    const isEKiosk = formData.isEKiosk === 'true' || formData.isEKiosk === true;
    const shouldVerifyViaIpAddress = formData.shouldVerifyViaIpAddress === 'true' || formData.shouldVerifyViaIpAddress === true;

    console.log('ADD FORM DATA:', formData);
    await createKioskApi({
      name: formData.name,
      mappedServicesGuidList: formData.mappedServicesGuidList || [],
      code: formData.code,
      isEKiosk: isEKiosk,
      ipAddress: formData.ipAddress || "",
      shouldVerifyViaIpAddress: shouldVerifyViaIpAddress,
    });

    queryClient.invalidateQueries({ queryKey: ["kiosks"] });
  };

  const getEditFields = (): FormField[] => {
    if (!selectedKiosk) return [];

    const selectedServiceGuids = selectedKiosk.mappedServices.map(
      (s) => s.guid,
    );

    // const selectedMediasGuid = selectedKiosk.mappedMedias.map(
    //   (md) => md.guid,
    // );

    return [
      {
        name: "name",
        label: "Kiosk Name",
        type: "text",
        value: selectedKiosk.name,
        maxLength: KIOSK_NAME_LENGTH,
        required: true,
        placeholder: "Enter kiosk name",
      },
      {
        name: "code",
        label: "Kiosk Code",
        type: "text",
        value: selectedKiosk.code,
        required: true,
        maxLength: KIOSK_CODE_LENGTH,
        placeholder: "Enter kiosk code",
      },
      {
        name: 'isEKiosk',
        label: 'Is E-Kiosk',
        type: 'select',
        value: selectedKiosk.isEKiosk,
        required: true,
        options: [
          { label: 'Yes', value: true },
          { label: 'No', value: false }
        ]
      },
      {
        name: "mappedServicesGuidList",
        label: "Mapped Services",
        type: "text",
        value: selectedServiceGuids,
        required: true,
        renderCustom: (value, onChange, disabled) => {
          const selectedServices = Array.isArray(value) ? value : [];

          return (
            <div className="space-y-3">
              <p className="text-sm text-gray-600 mb-2">Services</p>
              {availableServices?.map((availableService) => {
                const isChecked = selectedServices.includes(
                  availableService.guid,
                );

                return (
                  <div
                    key={availableService.guid}
                    className="flex items-center gap-3 p-3 border border-gray-200 rounded-md bg-gray-50"
                  >
                    <input
                      type="checkbox"
                      id={`edit-service-${availableService.guid}`}
                      checked={isChecked}
                      onChange={(e) => {
                        if (e.target.checked) {
                          onChange([
                            ...selectedServices,
                            availableService.guid,
                          ]);
                        } else {
                          onChange(
                            selectedServices.filter(
                              (guid: string) => guid !== availableService.guid,
                            ),
                          );
                        }
                      }}
                      disabled={disabled}
                      className="w-4 h-4 text-blue-600 border-gray-300 rounded focus:ring-blue-500"
                    />
                    <label
                      htmlFor={`edit-service-${availableService.guid}`}
                      className="ml-3 text-sm text-gray-800 cursor-pointer"
                    >
                      {availableService.name}
                    </label>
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
      //Kiosk Media
      // {
      //   name: "mappedMediaList",
      //   label: "Mapped Media",
      //   type: "text",
      //   value: (() => {
      //     const firstMedia = selectedKiosk.mappedMedias?.[0];
      //     const inferredType = firstMedia
      //       ? firstMedia.mediaTypeId === 1
      //         ? "videos"
      //         : "images"
      //       : null;
      //     return {
      //       type: inferredType as "images" | "videos" | null,
      //       guids: selectedMediasGuid,
      //     };
      //   })(),
      //   required: true,
      //   renderCustom: (value, onChange, disabled) => {
      //     const mediaValue: { type: "images" | "videos" | null; guids: string[] } =
      //       value ?? { type: null, guids: [] };
      //     const selectedGuids = Array.isArray(mediaValue.guids)
      //       ? mediaValue.guids
      //       : [];
      //     const activeType = mediaValue.type;

      //     const activeList =
      //       activeType === "images"
      //         ? (imagesList?.files ?? [])
      //         : activeType === "videos"
      //         ? (videoList?.files ?? [])
      //         : [];

      //     return (
      //       <div className="space-y-3">
      //         {/* Toggle */}
      //         <div className="flex items-center gap-2 p-1 bg-gray-100 rounded-lg w-fit">
      //           {(["images", "videos"] as const).map((type) => (
      //             <button
      //               key={type}
      //               type="button"
      //               disabled={disabled}
      //               onClick={() =>
      //                 onChange({
      //                   type: activeType === type ? null : type,
      //                   guids: [],
      //                 })
      //               }
      //               className={`px-4 py-1.5 text-sm rounded-md font-medium transition-colors capitalize ${
      //                 activeType === type
      //                   ? "bg-white text-blue-600 shadow-sm"
      //                   : "text-gray-500 hover:text-gray-700"
      //               }`}
      //             >
      //               {type}
      //             </button>
      //           ))}
      //         </div>

      //         {/* List — only shown once a type is selected */}
      //         {activeType !== null && (
      //           <>
      //             <p className="text-sm text-gray-600 capitalize">{activeType}</p>

      //             {activeList.map((file) => {
      //               const isChecked = selectedGuids.includes(file.guid);

      //               return (
      //                 <div
      //                   key={file.guid}
      //                   className="flex items-center gap-3 p-3 border border-gray-200 rounded-md bg-gray-50"
      //                 >
      //                   {activeType === "videos" ? (
      //                     // Radio — single select for videos
      //                     <input
      //                       type="radio"
      //                       id={`edit-media-${file.guid}`}
      //                       name="mappedMediaList-video"
      //                       checked={isChecked}
      //                       onChange={() =>
      //                         onChange({ type: activeType, guids: [file.guid] })
      //                       }
      //                       disabled={disabled}
      //                       className="w-4 h-4 text-blue-600 border-gray-300 focus:ring-blue-500 cursor-pointer"
      //                     />
      //                   ) : (
      //                     // Checkbox — multi select for images
      //                     <input
      //                       type="checkbox"
      //                       id={`edit-media-${file.guid}`}
      //                       checked={isChecked}
      //                       onChange={(e) => {
      //                         onChange({
      //                           type: activeType,
      //                           guids: e.target.checked
      //                             ? [...selectedGuids, file.guid]
      //                             : selectedGuids.filter(
      //                                 (guid: string) => guid !== file.guid,
      //                               ),
      //                         });
      //                       }}
      //                       disabled={disabled}
      //                       className="w-4 h-4 text-blue-600 border-gray-300 rounded focus:ring-blue-500 cursor-pointer"
      //                     />
      //                   )}
      //                   <label
      //                     htmlFor={`edit-media-${file.guid}`}
      //                     className="ml-3 text-sm text-gray-800 cursor-pointer"
      //                   >
      //                     {file.filename}
      //                   </label>
      //                 </div>
      //               );
      //             })}

      //             {activeList.length === 0 && (
      //               <p className="text-sm text-gray-400 italic">
      //                 No {activeType} available
      //               </p>
      //             )}
      //           </>
      //         )}
      //       </div>
      //     );
      //   },
      // },
    ];
  };

  const getAddFields = (): AddFormField[] => {
    return [
      {
        name: "name",
        label: "Kiosk Name",
        type: "text",
        required: true,
        maxLength: KIOSK_NAME_LENGTH,
        placeholder: "Enter kiosk name",
        defaultValue: "",
      },
      {
        name: "code",
        label: "Kiosk Code",
        type: "text",
        required: true,
        maxLength: KIOSK_CODE_LENGTH,
        placeholder: "Enter kiosk code",
        defaultValue: "",
      },
      {
        name: 'isEKiosk',
        label: 'Is E-Kiosk',
        type: 'select',
        required: true,
        defaultValue: false,
        options: [
          { label: 'Yes', value: true },
          { label: 'No', value: false }
        ]
      },
      {
        name: "mappedServicesGuidList",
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
                const isChecked = selectedServices.includes(
                  availableService.guid,
                );

                return (
                  <div
                    key={availableService.guid}
                    className="flex items-center gap-3 p-3 border border-gray-200 rounded-md bg-gray-50"
                  >
                    <input
                      type="checkbox"
                      id={`add-service-${availableService.guid}`}
                      checked={isChecked}
                      onChange={(e) => {
                        if (e.target.checked) {
                          onChange([
                            ...selectedServices,
                            availableService.guid,
                          ]);
                        } else {
                          onChange(
                            selectedServices.filter(
                              (guid: string) => guid !== availableService.guid,
                            ),
                          );
                        }
                      }}
                      disabled={disabled}
                      className="w-4 h-4 text-blue-600 border-gray-300 rounded focus:ring-blue-500"
                    />
                    <label
                      htmlFor={`add-service-${availableService.guid}`}
                      className="ml-3 text-sm text-gray-800 cursor-pointer"
                    >
                      {availableService.name}
                    </label>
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
          <div className="text-gray-500">Loading...</div>
        </div>
      )}

      {error && (
        <div className="flex items-center justify-center p-12">
          <div className="text-red-500">Error: {error.message}</div>
        </div>
      )}

      {!isLoading && !error && (!kiosks || kiosks.length === 0) && (
        <div className="flex items-center justify-center p-12">
          <div className="text-gray-500">No data found</div>
        </div>
      )}

      {!isLoading && !error && kiosks && kiosks.length > 0 && (
        <>

          <div className="overflow-x-auto">
            <table className="w-full">
              <thead>
                <tr className="bg-primary border-b border-gray-200">
                  <th className="table-header-cell px-6 py-3 text-middle text-sm border-r border-gray-200">
                    Kiosk Name
                  </th>
                  <th className="table-header-cell px-6 py-3 text-middle text-sm border-r border-gray-200">
                    Code
                  </th>
                  <th className="table-header-cell px-6 py-3 text-middle text-sm border-r border-gray-200">
                    E-Kiosk
                  </th>
                  <th className="table-header-cell px-6 py-3 text-middle text-sm border-r border-gray-200">
                    Services
                  </th>
                  {/* <th className="table-header-cell px-6 py-3 text-middle text-sm border-r border-gray-200">
                    Media
                  </th> */}
                  <th className="table-header-cell px-2 py-3 text-middle text-sm border-r border-gray-200 w-20">
                    Actions
                  </th>
                </tr>
              </thead>
              <tbody>
                {paginatedKiosks.map((kiosk, index) => (
                  <tr
                    key={kiosk.guid || index}
                    className={`border-b border-gray-200 ${index % 2 === 0 ? 'bg-white' : 'bg-gray-100'
                      } hover:bg-gray-100`}
                  >
                    <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                      {kiosk.name}
                    </td>
                    <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                      {kiosk.code}
                    </td>
                    <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                      <span className={`inline-flex items-center px-2 py-1 rounded text-xs font-medium ${
                        kiosk.isEKiosk 
                          ? 'bg-green-100 text-green-700' 
                          : 'bg-gray-100 text-gray-700'
                      }`}>
                        {kiosk.isEKiosk ? 'Yes' : 'No'}
                      </span>
                    </td>
                    <td className="px-6 py-4 border-r border-gray-200">
                      {kiosk.mappedServices && kiosk.mappedServices.length > 0 ? (
                        <div className="flex flex-wrap gap-2">
                          {kiosk.mappedServices.map((service, idx) => (
                            <span
                              key={idx}
                              className="inline-flex items-center px-2 py-1 rounded bg-blue-100 text-blue-700 text-xs"
                            >
                              {service.name}
                            </span>
                          ))}
                        </div>
                      ) : (
                        <span>-</span>
                      )}
                    </td>
                    {/* <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                      {(() => {
                        const videos = kiosk.mappedMedias?.filter((m) => m.mediaTypeId === 1).length ?? 0;
                        const images = kiosk.mappedMedias?.filter((m) => m.mediaTypeId === 2).length ?? 0;
                        return [
                          videos > 0 && `Videos: ${videos}`,
                          images > 0 && `Images: ${images}`,
                        ]
                          .filter(Boolean)
                          .join(", ") || "—";
                      })()}
                    </td> */}
                    <td className="px-6 py-4">
                      <div className="p-0.5 flex items-center justify-center gap-x-0.5">
                        <button
                          onClick={() => handleEditClick(kiosk)}
                          className="btn-icon btn-icon-edit cursor-pointer"
                          title="Edit"
                        >
                          <Pencil size={18} />
                        </button>
                        <button
                          onClick={() => handleDeleteClick(kiosk)}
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
            totalItems={kiosks.length}
            itemLabel="kiosks"
            onPageChange={handlePageChange}
          />
        </>
      )}

      <DeleteModal
        isOpen={isDeleteOpen}
        onClose={() => setIsDeleteOpen(false)}
        itemName={selectedKiosk?.name || ""}
        onConfirm={handleDeleteConfirm}
      />

      <EditModal
        isOpen={isEditOpen}
        onClose={() => setIsEditOpen(false)}
        title="Edit Kiosk"
        fields={getEditFields()}
        onConfirm={handleEditConfirm}
      />

      <AddModal
        isOpen={isAddModalOpen}
        onClose={() => setIsAddModalOpen(false)}
        title="Add Kiosk"
        fields={getAddFields()}
        onConfirm={handleAddConfirm}
      />
    </>
  );
};

export default KioskTable;
