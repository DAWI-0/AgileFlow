
import api from "./api";
import type {
  CreateProjectDto,
  ProjectResponseDto,
} from "../types/project";

const projectService = {
  async getAllProjects(): Promise<ProjectResponseDto[]> {
    const response = await api.get<ProjectResponseDto[]>("/Project");
    return response.data;
  },

  async getProjectById(id: string): Promise<ProjectResponseDto> {
    const response = await api.get<ProjectResponseDto>(`/Project/${id}`);
    return response.data;
  },

  async createProject(
    data: CreateProjectDto
  ): Promise<ProjectResponseDto> {
    const response = await api.post<ProjectResponseDto>("/Project", data);
    return response.data;
  },

  async updateProject(
    id: string,
    data: CreateProjectDto
  ): Promise<void> {
    await api.put(`/Project/${id}`, data);
  },

  async deleteProject(id: string): Promise<void> {
    await api.delete(`/Project/${id}`);
  },
};

export default projectService;
