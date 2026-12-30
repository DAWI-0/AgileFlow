
export const ProjectRole = {
  ProductOwner: 0,
  ScrumMaster: 1,
  Developer: 2,
} as const;

export type ProjectRole =
  (typeof ProjectRole)[keyof typeof ProjectRole];

export interface AddProjectMemberDto {
  userId: string;
  role: ProjectRole;
}

export interface ProjectMemberResponseDto {
  id: string;
  projectId: string;
  userId: string;
  firstName: string;
  lastName: string;
  email: string;
  role: ProjectRole;
  joinedAt: string;
}
