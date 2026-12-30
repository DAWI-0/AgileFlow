import api from "./api";
import type {
  AddProjectMemberDto,
  ProjectMemberResponseDto,
} from "../types/projectMember";

const projectMemberService = {
  async getMembers(projectId: string): Promise<ProjectMemberResponseDto[]> {
    const response = await api.get<ProjectMemberResponseDto[]>(
      `/projects/${projectId}/members`
    );

    return response.data;
  },

  async addMember(
    projectId: string,
    data: AddProjectMemberDto
  ): Promise<ProjectMemberResponseDto> {
    const response = await api.post<ProjectMemberResponseDto>(
      `/projects/${projectId}/members`,
      data
    );

    return response.data;
  },

  async updateMemberRole(
    projectId: string,
    memberId: string,
    data: AddProjectMemberDto
  ): Promise<void> {
    await api.put(
      `/projects/${projectId}/members/${memberId}`,
      data
    );
  },

  async removeMember(
    projectId: string,
    memberId: string
  ): Promise<void> {
    await api.delete(
      `/projects/${projectId}/members/${memberId}`
    );
  },
};

export default projectMemberService;