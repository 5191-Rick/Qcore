import { useState } from "react";
import { useQuery, useQueryClient } from "@tanstack/react-query";
import { useOutletContext } from "react-router-dom";
import {
  assignImagesDisplay,
  assignVideoDisplay,
  clearDisplayMedia,
  fetchDisplayListApi,
  fetchServicePointListApi,
} from "../../../api/configuration";
import {
  deleteDisplayApi,
  editDisplayApi,
  createDisplayApi,
} from "../../../api/configuration";
import { Pencil, Trash2 } from "lucide-react";
import DeleteModal from "../components/DeleteModal";
import EditModal, { FormField } from "../components/EditModal";
import AddModal, { FormField as AddFormField } from "../components/AddModal";
import { DisplayResponse } from "../../../types/Configuration";
import Pagination from "../components/pagination";
import { usePagination } from "../hooks/usePagination";
import { getImagesList, getVideoList } from "../../../api/mediaApi";

interface OutletContext {
  isAddModalOpen: boolean;
  setIsAddModalOpen: (open: boolean) => void;
}

const DISPLAY_NAME_LENGTH: number = 256;
const DISPLAY_CODE_LENGTH: number = 64;
const DISPLAY_MARQUEE_LENGTH: number = 256;

const DisplayTable = () => {
  const queryClient = useQueryClient();
  const { isAddModalOpen, setIsAddModalOpen } =
    useOutletContext<OutletContext>();
  const [isDeleteOpen, setIsDeleteOpen] = useState(false);
  const [isEditOpen, setIsEditOpen] = useState(false);
  const [selectedDisplay, setSelectedDisplay] =
    useState<DisplayResponse | null>(null);

  const {
    data: displays,
    isLoading,
    error,
  } = useQuery({
    queryKey: ["displays"],
    queryFn: fetchDisplayListApi,
  });

  const { data: availableServicePoints } = useQuery({
    queryKey: ["servicePointModules"],
    queryFn: fetchServicePointListApi,
  });

    const { data: videoList } = useQuery({
    queryKey: ["videoList"],
    queryFn: getVideoList,
  });

    const { data: imagesList } = useQuery({
    queryKey: ["imagesList"],
    queryFn: getImagesList,
  });

  const {
    currentPage,
    totalPages,
    paginatedData: paginatedDisplays,
    handlePageChange,
    resetToFirstPage,
  } = usePagination({ data: displays });

  const handleDeleteClick = (display: DisplayResponse) => {
    setSelectedDisplay(display);
    setIsDeleteOpen(true);
  };

  const handleEditClick = (display: DisplayResponse) => {
    setSelectedDisplay(display);
    setIsEditOpen(true);
  };

  const handleDeleteConfirm = async () => {
    if (!selectedDisplay) return;
    await clearDisplayMedia(selectedDisplay.guid);
    await deleteDisplayApi(selectedDisplay.guid);
    queryClient.invalidateQueries({ queryKey: ["displays"] });
  };

  const handleEditConfirm = async (formData: Record<string, any>) => {
    if (!selectedDisplay) return;

    const media: { type: "images" | "videos" | null; guids: string[] } =
      formData.mappedMediaList ?? { type: null, guids: [] };

    await editDisplayApi({
      guid: selectedDisplay.guid,
      name: formData.name,
      code: formData.code,
      marquee: formData.marquee,
      mappedServicePointsGuidList: formData.mappedServicePointsGuidList || [],
    });

    if (media.type === "videos" && media.guids.length > 0) {
      await assignVideoDisplay(selectedDisplay.guid, media.guids[0]);
    } else if (media.type === "images" && media.guids.length > 0) {
      await assignImagesDisplay(selectedDisplay.guid, media.guids);
    } else {
      await clearDisplayMedia(selectedDisplay.guid);
    }

    queryClient.invalidateQueries({ queryKey: ["displays"] });
  };


  const handleAddConfirm = async (formData: Record<string, any>) => {

    await createDisplayApi({
      name: formData.name,
      code: formData.code,
      marquee: formData.marquee,
      mappedServicePointsGuidList: formData.mappedServicePointsGuidList || [],
    });

    queryClient.invalidateQueries({ queryKey: ["displays"] });
    resetToFirstPage();
  };

  const getEditFields = (): FormField[] => {
    if (!selectedDisplay) return [];

    const selectedServicePointGuids = selectedDisplay.mappedServicePoints.map(
      (sp) => sp.guid,
    );

    const selectedMediasGuid = selectedDisplay.mappedMedias.map(
      (md) => md.guid,
    );

    return [
      {
        name: "name",
        label: "Display Name",
        type: "text",
        value: selectedDisplay.name,
        maxLength: DISPLAY_NAME_LENGTH,
        required: true,
        placeholder: "Enter display name",
      },
      {
        name: "code",
        label: "Display Code",
        type: "text",
        value: selectedDisplay.code,
        maxLength: DISPLAY_CODE_LENGTH,
        required: true,
        placeholder: "Enter unique display code",
      },
      {
        name: "marquee",
        label: "Marquee",
        type: "text",
        value: selectedDisplay.marquee,
        maxLength: DISPLAY_MARQUEE_LENGTH,
        required: true,
        placeholder: "Enter Scrolling Text",
      },
      {
        name: "mappedServicePointsGuidList",
        label: "Mapped Service Points",
        type: "text",
        value: selectedServicePointGuids,
        required: true,
        renderCustom: (value, onChange, disabled) => {
          const selectedServicePoints = Array.isArray(value) ? value : [];

          return (
            <div className="space-y-3">
              <p className="text-sm text-gray-600 mb-2">Service Points</p>
              {availableServicePoints?.map((availableServicePoint) => {
                const isChecked = selectedServicePoints.includes(
                  availableServicePoint.guid,
                );

                return (
                  <div
                    key={availableServicePoint.guid}
                    className="flex items-center gap-3 p-3 border border-gray-200 rounded-md bg-gray-50"
                  >
                    <input
                      type="checkbox"
                      id={`edit-servicepoint-${availableServicePoint.guid}`}
                      checked={isChecked}
                      onChange={(e) => {
                        if (e.target.checked) {
                          onChange([
                            ...selectedServicePoints,
                            availableServicePoint.guid,
                          ]);
                        } else {
                          onChange(
                            selectedServicePoints.filter(
                              (guid: string) =>
                                guid !== availableServicePoint.guid,
                            ),
                          );
                        }
                      }}
                      disabled={disabled}
                      className="w-4 h-4 text-blue-600 border-gray-300 rounded focus:ring-blue-500 cursor-pointer"
                    />
                    <label
                      htmlFor={`edit-servicepoint-${availableServicePoint.guid}`}
                      className="ml-3 text-sm text-gray-800 cursor-pointer"
                    >
                      {availableServicePoint.name}
                    </label>
                  </div>
                );
              })}

              {!availableServicePoints ||
              availableServicePoints.length === 0 ? (
                <p className="text-sm text-gray-400 italic">
                  No service points available
                </p>
              ) : null}
            </div>
          );
        },
      },
      {
        name: "mappedMediaList",
        label: "Mapped Media",
        type: "text",
        value: (() => {
          const firstMedia = selectedDisplay.mappedMedias?.[0];
          const inferredType = firstMedia
            ? firstMedia.mediaTypeId === 1
              ? "videos"
              : "images"
            : null;
          return {
            type: inferredType as "images" | "videos" | null,
            guids: selectedMediasGuid,
          };
        })(),
        required: true,
        renderCustom: (value, onChange, disabled) => {
          const mediaValue: { type: "images" | "videos" | null; guids: string[] } =
            value ?? { type: null, guids: [] };
          const selectedGuids = Array.isArray(mediaValue.guids)
            ? mediaValue.guids
            : [];
          const activeType = mediaValue.type;

          const activeList =
            activeType === "images"
              ? (imagesList?.files ?? [])
              : activeType === "videos"
              ? (videoList?.files ?? [])
              : [];

          return (
            <div className="space-y-3">
              {/* Toggle */}
              <div className="flex items-center gap-2 p-1 bg-gray-100 rounded-lg w-fit">
                {(["images", "videos"] as const).map((type) => (
                  <button
                    key={type}
                    type="button"
                    disabled={disabled}
                    onClick={() =>
                      onChange({
                        type: activeType === type ? null : type,
                        guids: [],
                      })
                    }
                    className={`px-4 py-1.5 text-sm rounded-md font-medium transition-colors capitalize ${
                      activeType === type
                        ? "bg-white text-blue-600 shadow-sm"
                        : "text-gray-500 hover:text-gray-700"
                    }`}
                  >
                    {type}
                  </button>
                ))}
              </div>

              {/* List — only shown once a type is selected */}
              {activeType !== null && (
                <>
                  <p className="text-sm text-gray-600 capitalize">{activeType}</p>

                  {activeList.map((file) => {
                    const isChecked = selectedGuids.includes(file.guid);

                    return (
                      <div
                        key={file.guid}
                        className="flex items-center gap-3 p-3 border border-gray-200 rounded-md bg-gray-50"
                      >
                        {activeType === "videos" ? (
                          // Radio — single select for videos
                          <input
                            type="radio"
                            id={`edit-media-${file.guid}`}
                            name="mappedMediaList-video"
                            checked={isChecked}
                            onChange={() =>
                              onChange({ type: activeType, guids: [file.guid] })
                            }
                            disabled={disabled}
                            className="w-4 h-4 text-blue-600 border-gray-300 focus:ring-blue-500 cursor-pointer"
                          />
                        ) : (
                          // Checkbox — multi select for images
                          <input
                            type="checkbox"
                            id={`edit-media-${file.guid}`}
                            checked={isChecked}
                            onChange={(e) => {
                              onChange({
                                type: activeType,
                                guids: e.target.checked
                                  ? [...selectedGuids, file.guid]
                                  : selectedGuids.filter(
                                      (guid: string) => guid !== file.guid,
                                    ),
                              });
                            }}
                            disabled={disabled}
                            className="w-4 h-4 text-blue-600 border-gray-300 rounded focus:ring-blue-500 cursor-pointer"
                          />
                        )}
                        <label
                          htmlFor={`edit-media-${file.guid}`}
                          className="ml-3 text-sm text-gray-800 cursor-pointer"
                        >
                          {file.filename}
                        </label>
                      </div>
                    );
                  })}

                  {activeList.length === 0 && (
                    <p className="text-sm text-gray-400 italic">
                      No {activeType} available
                    </p>
                  )}
                </>
              )}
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
        label: "Display Name",
        type: "text",
        maxLength: DISPLAY_NAME_LENGTH,
        required: true,
        placeholder: "Enter display name",
        defaultValue: "",
      },
      {
        name: "code",
        label: "Display Code",
        type: "text",
        maxLength: DISPLAY_CODE_LENGTH,
        required: true,
        placeholder: "Enter unique display code",
        defaultValue: "",
      },
      {
        name: "marquee",
        label: "Marquee",
        type: "text",
        maxLength: DISPLAY_MARQUEE_LENGTH,
        required: true,
        placeholder: "Enter Scrolling Text",
        defaultValue: "",
      },
      {
        name: "mappedServicePointsGuidList",
        label: "Mapped Service Points",
        type: "text",
        required: true,
        defaultValue: [],
        renderCustom: (value, onChange, disabled) => {
          const selectedServicePoints = Array.isArray(value) ? value : [];

          return (
            <div className="space-y-3">
              <p className="text-sm text-gray-600 mb-2">Service Points</p>
              {availableServicePoints?.map((availableServicePoint) => {
                const isChecked = selectedServicePoints.includes(
                  availableServicePoint.guid,
                );

                return (
                  <div
                    key={availableServicePoint.guid}
                    className="flex items-center gap-3 p-3 border border-gray-200 rounded-md bg-gray-50"
                  >
                    <input
                      type="checkbox"
                      id={`add-servicepoint-${availableServicePoint.guid}`}
                      checked={isChecked}
                      onChange={(e) => {
                        if (e.target.checked) {
                          onChange([
                            ...selectedServicePoints,
                            availableServicePoint.guid,
                          ]);
                        } else {
                          onChange(
                            selectedServicePoints.filter(
                              (guid: string) =>
                                guid !== availableServicePoint.guid,
                            ),
                          );
                        }
                      }}
                      disabled={disabled}
                      className="w-4 h-4 text-blue-600 border-gray-300 rounded focus:ring-blue-500 cursor-pointer"
                    />
                    <label
                      htmlFor={`add-servicepoint-${availableServicePoint.guid}`}
                      className="ml-3 text-sm text-gray-800 cursor-pointer"
                    >
                      {availableServicePoint.name}
                    </label>
                  </div>
                );
              })}

              {!availableServicePoints ||
              availableServicePoints.length === 0 ? (
                <p className="text-sm text-gray-400 italic">
                  No service points available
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

      {!isLoading && !error && (!displays || displays.length === 0) && (
        <div className="flex items-center justify-center p-12">
          <div className="text-gray-500">No data found</div>
        </div>
      )}

      {!isLoading && !error && displays && displays.length > 0 && (
        <>
          <div className="overflow-x-auto">
            <table className="w-full">
              <thead>
                <tr className="bg-primary border-b border-gray-200">
                  <th className="table-header-cell px-6 py-3 text-middle text-sm border-r border-gray-200">
                    Display Name
                  </th>
                  <th className="table-header-cell px-6 py-3 text-middle text-sm border-r border-gray-200">
                    Mapped Service Points
                  </th>
                  <th className="table-header-cell px-6 py-3 text-middle text-sm border-r border-gray-200">
                    Marquee
                  </th>
                  <th className="table-header-cell px-6 py-3 text-middle text-sm border-r border-gray-200">
                    Code
                  </th>
                  <th className="table-header-cell px-6 py-3 text-middle text-sm border-r border-gray-200">
                    Media
                  </th>
                  <th className="table-header-cell px-2 py-3 text-middle text-sm border-r border-gray-200 w-20">
                    Actions
                  </th>
                </tr>
              </thead>
              <tbody>
                {paginatedDisplays.map((display, index) => (
                  <tr
                    key={display.guid || index}
                    className={`border-b border-gray-200 ${
                      index % 2 === 0 ? "bg-white" : "bg-gray-100"
                    } hover:bg-gray-100`}
                  >
                    <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                      {display.name}
                    </td>
                    <td className="px-6 py-4 border-r border-gray-200">
                      {display.mappedServicePoints &&
                      display.mappedServicePoints.length > 0 ? (
                        <div className="flex flex-wrap gap-2">
                          {display.mappedServicePoints.map(
                            (servicePoint, idx) => (
                              <span
                                key={idx}
                                className="inline-flex items-center px-2 py-1 rounded bg-blue-100 text-blue-700 text-xs"
                              >
                                {servicePoint.name}
                              </span>
                            ),
                          )}
                        </div>
                      ) : (
                        <span className="text-gray-400 text-sm">
                          No service points mapped
                        </span>
                      )}
                    </td>
                    <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                      {display.marquee}
                    </td>
                    <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                      {display.code}
                    </td>
                    <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                      {(() => {
                        const videos = display.mappedMedias?.filter((m) => m.mediaTypeId === 1).length ?? 0;
                        const images = display.mappedMedias?.filter((m) => m.mediaTypeId === 2).length ?? 0;
                        return [
                          videos > 0 && `Videos: ${videos}`,
                          images > 0 && `Images: ${images}`,
                        ]
                          .filter(Boolean)
                          .join(", ") || "—";
                      })()}
                    </td>
                    <td className="px-6 py-4">
                      <div className="p-0.5 flex items-center justify-center gap-x-0.5">
                        <button
                          onClick={() => handleEditClick(display)}
                          className="btn-icon btn-icon-edit cursor-pointer"
                          title="Edit"
                        >
                          <Pencil size={18} />
                        </button>
                        <button
                          onClick={() => handleDeleteClick(display)}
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
            totalItems={displays.length}
            itemLabel="displays"
            onPageChange={handlePageChange}
          />
        </>
      )}

      <DeleteModal
        isOpen={isDeleteOpen}
        onClose={() => setIsDeleteOpen(false)}
        itemName={selectedDisplay?.name || ""}
        onConfirm={handleDeleteConfirm}
      />

      <EditModal
        isOpen={isEditOpen}
        onClose={() => setIsEditOpen(false)}
        title="Edit Display"
        fields={getEditFields()}
        onConfirm={handleEditConfirm}
      />

      <AddModal
        isOpen={isAddModalOpen}
        onClose={() => setIsAddModalOpen(false)}
        title="Add Display"
        fields={getAddFields()}
        onConfirm={handleAddConfirm}
      />
    </>
  );
};

export default DisplayTable;
