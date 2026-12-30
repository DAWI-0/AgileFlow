export enum WorkItemStatus {
  ToDo = 0,
  InProgress = 1,
  InReview = 2,
  Done = 3,
}

export enum WorkItemPriority {
  Low = 0,
  Medium = 1,
  High = 2,
  Critical = 3,
}

export enum WorkItemType {
  Task = 0,
  Bug = 1,
  TechnicalTask = 2,
  TestCase = 3,
  Improvement = 4,
  Spike = 5,
}

export interface WorkItemResponseDto {
  id: string;
  title: string;
  description: string;
  type: WorkItemType;
  status: WorkItemStatus;
  priority: WorkItemPriority;
  projectId: string;
  projectName: string;
  userStoryId: string | null;
  assignedToId: string | null;
  createdAt: string;
}

export interface UpdateWorkItemStatusDto {
  status: WorkItemStatus;
}
