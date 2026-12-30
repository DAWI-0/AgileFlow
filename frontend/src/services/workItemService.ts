import api from "./api";
import type {
  WorkItemResponseDto,
  UpdateWorkItemStatusDto,
} from "../types/workItem";

const workItemService = {
  async getMyTasks(): Promise<WorkItemResponseDto[]> {
    const response = await api.get<WorkItemResponseDto[]>(
      "/work-items/my-tasks"
    );

    return response.data;
  },

  async updateStatus(
    workItemId: string,
    data: UpdateWorkItemStatusDto
  ): Promise<void> {
    await api.patch(`/work-items/${workItemId}/status`, data);
  },
};

export default workItemService;
