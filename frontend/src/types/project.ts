export interface CreateProjectDto {
  name: string;
  description: string;
}

export interface ProjectResponseDto {
  id: string;
  name: string;
  description: string;
  createdById: string;
  createdAt: string;
}