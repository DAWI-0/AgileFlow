import { useCallback, useEffect, useMemo, useState } from "react";
import {
  Alert,
  Box,
  Card,
  CardContent,
  CircularProgress,
  FormControl,
  MenuItem,
  Select,
  TextField,
  Typography,
  InputAdornment,
  Chip,
} from "@mui/material";

import SearchOutlinedIcon from "@mui/icons-material/SearchOutlined";
import AssignmentOutlinedIcon from "@mui/icons-material/AssignmentOutlined";
import RadioButtonUncheckedOutlinedIcon from "@mui/icons-material/RadioButtonUncheckedOutlined";
import PendingActionsOutlinedIcon from "@mui/icons-material/PendingActionsOutlined";
import CheckCircleOutlineOutlinedIcon from "@mui/icons-material/CheckCircleOutlineOutlined";

import Sidebar from "../layouts/Sidebar";
import Topbar from "../layouts/Topbar";

import workItemService from "../services/workItemService";

import {
  WorkItemPriority,
  WorkItemStatus,
  WorkItemType,
} from "../types/workItem";

import type { WorkItemResponseDto } from "../types/workItem";

const statusLabels: Record<WorkItemStatus, string> = {
  [WorkItemStatus.ToDo]: "To Do",
  [WorkItemStatus.InProgress]: "In Progress",
  [WorkItemStatus.InReview]: "In Review",
  [WorkItemStatus.Done]: "Done",
};

const priorityLabels: Record<WorkItemPriority, string> = {
  [WorkItemPriority.Low]: "Low",
  [WorkItemPriority.Medium]: "Medium",
  [WorkItemPriority.High]: "High",
  [WorkItemPriority.Critical]: "Critical",
};

const typeLabels: Record<WorkItemType, string> = {
  [WorkItemType.Task]: "Task",
  [WorkItemType.Bug]: "Bug",
  [WorkItemType.TechnicalTask]: "Technical Task",
  [WorkItemType.TestCase]: "Test Case",
  [WorkItemType.Improvement]: "Improvement",
  [WorkItemType.Spike]: "Spike",
};

const statusColors: Record<WorkItemStatus, string> = {
  [WorkItemStatus.ToDo]: "#A99F8D",
  [WorkItemStatus.InProgress]: "#68745B",
  [WorkItemStatus.InReview]: "#B79A64",
  [WorkItemStatus.Done]: "#56816A",
};

const priorityColors: Record<WorkItemPriority, string> = {
  [WorkItemPriority.Low]: "#A99F8D",
  [WorkItemPriority.Medium]: "#68745B",
  [WorkItemPriority.High]: "#BD8068",
  [WorkItemPriority.Critical]: "#C45151",
};

function MyTasksPage() {
  const [tasks, setTasks] = useState<WorkItemResponseDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [updatingId, setUpdatingId] = useState<string | null>(null);
  const [error, setError] = useState("");
  const [search, setSearch] = useState("");
  const [statusFilter, setStatusFilter] = useState("all");
  const [priorityFilter, setPriorityFilter] = useState("all");

  const fetchTasks = useCallback(async () => {
    try {
      setError("");
      const data = await workItemService.getMyTasks();
      setTasks(data);
    } catch {
      setError("Unable to load your tasks. Please try again.");
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    fetchTasks();
  }, [fetchTasks]);

  const handleStatusChange = async (
    task: WorkItemResponseDto,
    newStatus: WorkItemStatus
  ) => {
    if (task.status === newStatus) return;

    try {
      setUpdatingId(task.id);
      setError("");

      await workItemService.updateStatus(task.id, {
        status: newStatus,
      });

      setTasks((current) =>
        current.map((item) =>
          item.id === task.id ? { ...item, status: newStatus } : item
        )
      );
    } catch {
      setError("Unable to update the task status.");
    } finally {
      setUpdatingId(null);
    }
  };

  const filteredTasks = useMemo(() => {
    return tasks.filter((task) => {
      const searchValue = search.toLowerCase();

      const matchesSearch =
        task.title.toLowerCase().includes(searchValue) ||
        task.description.toLowerCase().includes(searchValue) ||
        (task.projectName || "").toLowerCase().includes(searchValue);

      const matchesStatus =
        statusFilter === "all" ||
        task.status === Number(statusFilter);

      const matchesPriority =
        priorityFilter === "all" ||
        task.priority === Number(priorityFilter);

      return matchesSearch && matchesStatus && matchesPriority;
    });
  }, [tasks, search, statusFilter, priorityFilter]);

  const totalTasks = tasks.length;
  const todoTasks = tasks.filter(
    (task) => task.status === WorkItemStatus.ToDo
  ).length;
  const inProgressTasks = tasks.filter(
    (task) => task.status === WorkItemStatus.InProgress
  ).length;
  const doneTasks = tasks.filter(
    (task) => task.status === WorkItemStatus.Done
  ).length;

  const statCards = [
    {
      label: "Total Tasks",
      value: totalTasks,
      icon: <AssignmentOutlinedIcon />,
      color: "#68745B",
      background: "#DCE3D4",
    },
    {
      label: "To Do",
      value: todoTasks,
      icon: <RadioButtonUncheckedOutlinedIcon />,
      color: "#A99F8D",
      background: "#ECE9DF",
    },
    {
      label: "In Progress",
      value: inProgressTasks,
      icon: <PendingActionsOutlinedIcon />,
      color: "#68745B",
      background: "#DCE3D4",
    },
    {
      label: "Completed",
      value: doneTasks,
      icon: <CheckCircleOutlineOutlinedIcon />,
      color: "#56816A",
      background: "#E0ECE3",
    },
  ];

  return (
    <Box sx={{ display: "flex", minHeight: "100vh", bgcolor: "#F7F6F1" }}>
      <Sidebar />

      <Box
        component="main"
        sx={{
          flexGrow: 1,
          minWidth: 0,
          p: { xs: 3, md: 4 },
        }}
      >
        <Topbar />

        <Box sx={{ mb: 4 }}>
          <Typography
            sx={{
              fontFamily: "Manrope, sans-serif",
              fontSize: 26,
              fontWeight: 800,
              color: "#292923",
            }}
          >
            My Tasks
          </Typography>

          <Typography sx={{ fontSize: 14, color: "#77766D", mt: 0.5 }}>
            Track and manage the tasks assigned to you.
          </Typography>
        </Box>

        {error && (
          <Alert
            severity="error"
            sx={{ mb: 3 }}
            onClose={() => setError("")}
          >
            {error}
          </Alert>
        )}

        <Box
          sx={{
            display: "grid",
            gridTemplateColumns: {
              xs: "repeat(2, 1fr)",
              md: "repeat(4, 1fr)",
            },
            gap: 2,
            mb: 4,
          }}
        >
          {statCards.map((stat) => (
            <Card
              key={stat.label}
              elevation={0}
              sx={{
                border: "1px solid #E6E3DA",
                borderRadius: "12px",
                bgcolor: "#FFFFFF",
              }}
            >
              <CardContent sx={{ p: 2.5 }}>
                <Box
                  sx={{
                    display: "flex",
                    alignItems: "center",
                    justifyContent: "space-between",
                    mb: 2,
                  }}
                >
                  <Typography sx={{ fontSize: 13, color: "#77766D" }}>
                    {stat.label}
                  </Typography>

                  <Box
                    sx={{
                      width: 36,
                      height: 36,
                      borderRadius: "10px",
                      bgcolor: stat.background,
                      color: stat.color,
                      display: "flex",
                      alignItems: "center",
                      justifyContent: "center",
                    }}
                  >
                    {stat.icon}
                  </Box>
                </Box>

                <Typography
                  sx={{
                    fontFamily: "Manrope, sans-serif",
                    fontSize: 27,
                    fontWeight: 800,
                    color: "#292923",
                  }}
                >
                  {stat.value}
                </Typography>
              </CardContent>
            </Card>
          ))}
        </Box>

        <Box
          sx={{
            display: "flex",
            alignItems: "center",
            justifyContent: "space-between",
            gap: 2,
            flexWrap: "wrap",
            mb: 2.5,
          }}
        >
          <Box>
            <Typography
              sx={{
                fontFamily: "Manrope, sans-serif",
                fontSize: 18,
                fontWeight: 800,
                color: "#292923",
              }}
            >
              Assigned to me
            </Typography>

            <Typography sx={{ fontSize: 13, color: "#77766D", mt: 0.3 }}>
              {filteredTasks.length} task(s) found
            </Typography>
          </Box>

          <Box
            sx={{
              display: "flex",
              gap: 1.5,
              flexWrap: "wrap",
              width: { xs: "100%", md: "auto" },
            }}
          >
            <TextField
              size="small"
              placeholder="Search tasks..."
              value={search}
              onChange={(e) => setSearch(e.target.value)}
              sx={{
                width: { xs: "100%", sm: 210 },
                bgcolor: "#FFFFFF",
                "& .MuiOutlinedInput-root": {
                  borderRadius: "9px",
                  fontSize: 13,
                  "& fieldset": { borderColor: "#E6E3DA" },
                },
              }}
              slotProps={{
                input: {
                  startAdornment: (
                    <InputAdornment position="start">
                      <SearchOutlinedIcon
                        sx={{ fontSize: 19, color: "#A99F8D" }}
                      />
                    </InputAdornment>
                  ),
                },
              }}
            />

            <FormControl
              size="small"
              sx={{
                minWidth: 135,
                bgcolor: "#FFFFFF",
                "& .MuiOutlinedInput-notchedOutline": {
                  borderColor: "#E6E3DA",
                },
              }}
            >
              <Select
                value={statusFilter}
                onChange={(e) => setStatusFilter(e.target.value)}
                displayEmpty
                sx={{ borderRadius: "9px", fontSize: 13 }}
              >
                <MenuItem value="all">All statuses</MenuItem>
                {Object.entries(statusLabels).map(([value, label]) => (
                  <MenuItem key={value} value={value}>
                    {label}
                  </MenuItem>
                ))}
              </Select>
            </FormControl>

            <FormControl
              size="small"
              sx={{
                minWidth: 135,
                bgcolor: "#FFFFFF",
                "& .MuiOutlinedInput-notchedOutline": {
                  borderColor: "#E6E3DA",
                },
              }}
            >
              <Select
                value={priorityFilter}
                onChange={(e) => setPriorityFilter(e.target.value)}
                displayEmpty
                sx={{ borderRadius: "9px", fontSize: 13 }}
              >
                <MenuItem value="all">All priorities</MenuItem>
                {Object.entries(priorityLabels).map(([value, label]) => (
                  <MenuItem key={value} value={value}>
                    {label}
                  </MenuItem>
                ))}
              </Select>
            </FormControl>
          </Box>
        </Box>

        {loading ? (
          <Box sx={{ display: "flex", justifyContent: "center", py: 8 }}>
            <CircularProgress sx={{ color: "#68745B" }} />
          </Box>
        ) : filteredTasks.length === 0 ? (
          <Box
            sx={{
              textAlign: "center",
              py: 8,
              px: 3,
              bgcolor: "#FFFFFF",
              border: "1px solid #E6E3DA",
              borderRadius: "12px",
            }}
          >
            <AssignmentOutlinedIcon
              sx={{ fontSize: 42, color: "#A99F8D", mb: 1 }}
            />

            <Typography
              sx={{
                fontFamily: "Manrope, sans-serif",
                fontSize: 18,
                fontWeight: 700,
                color: "#292923",
                mb: 1,
              }}
            >
              {tasks.length === 0 ? "No tasks assigned yet" : "No tasks found"}
            </Typography>

            <Typography sx={{ fontSize: 14, color: "#77766D" }}>
              {tasks.length === 0
                ? "Tasks assigned to you will appear here."
                : "Try changing your search or filters."}
            </Typography>
          </Box>
        ) : (
          <Box sx={{ display: "flex", flexDirection: "column", gap: 2 }}>
            {filteredTasks.map((task) => (
              <Card
                key={task.id}
                elevation={0}
                sx={{
                  border: "1px solid #E6E3DA",
                  borderRadius: "12px",
                  bgcolor: "#FFFFFF",
                  transition: "all 0.2s ease",
                  "&:hover": {
                    borderColor: "#A99F8D",
                    boxShadow: "0 4px 16px rgba(41, 41, 35, 0.05)",
                  },
                }}
              >
                <CardContent
                  sx={{
                    p: 2.5,
                    "&:last-child": { pb: 2.5 },
                  }}
                >
                  <Box
                    sx={{
                      display: "flex",
                      justifyContent: "space-between",
                      alignItems: { xs: "flex-start", sm: "center" },
                      gap: 2,
                      flexWrap: "wrap",
                    }}
                  >
                    <Box sx={{ flex: 1, minWidth: 0 }}>
                      <Typography
                        sx={{
                          fontFamily: "Manrope, sans-serif",
                          fontSize: 16,
                          fontWeight: 700,
                          color: "#292923",
                          mb: 0.7,
                          wordBreak: "break-word",
                        }}
                      >
                        {task.title}
                      </Typography>

                      <Typography
                        sx={{
                          fontSize: 13,
                          color: "#77766D",
                          wordBreak: "break-word",
                          mb: 1.5,
                        }}
                      >
                        {task.description || "No description provided."}
                      </Typography>

                      <Box
                        sx={{
                          display: "flex",
                          gap: 1,
                          flexWrap: "wrap",
                          alignItems: "center",
                        }}
                      >
                        <Chip
                          size="small"
                          label={typeLabels[task.type] ?? "Task"}
                          sx={{
                            bgcolor: "#F7F6F1",
                            color: "#77766D",
                            fontSize: 11,
                            fontWeight: 600,
                          }}
                        />

                        <Chip
                          size="small"
                          label={priorityLabels[task.priority] ?? "Medium"}
                          sx={{
                            bgcolor: `${priorityColors[task.priority] ?? "#A99F8D"}18`,
                            color: priorityColors[task.priority] ?? "#A99F8D",
                            fontSize: 11,
                            fontWeight: 700,
                          }}
                        />

                        <Typography
                          sx={{ fontSize: 12, color: "#A99F8D" }}
                        >
                          {task.projectName || "Project"}
                        </Typography>
                      </Box>
                    </Box>

                    <Box
                      sx={{
                        display: "flex",
                        alignItems: "center",
                        gap: 1.5,
                        flexWrap: "wrap",
                      }}
                    >
                      <Box
                        sx={{
                          display: "flex",
                          alignItems: "center",
                          gap: 0.7,
                          px: 1.2,
                          py: 0.7,
                          borderRadius: "8px",
                          bgcolor: `${statusColors[task.status] ?? "#A99F8D"}18`,
                        }}
                      >
                        <Box
                          sx={{
                            width: 7,
                            height: 7,
                            borderRadius: "50%",
                            bgcolor: statusColors[task.status] ?? "#A99F8D",
                          }}
                        />
                        <Typography
                          sx={{
                            fontSize: 11,
                            fontWeight: 700,
                            color: statusColors[task.status] ?? "#A99F8D",
                          }}
                        >
                          {statusLabels[task.status] ?? "Unknown"}
                        </Typography>
                      </Box>

                      <FormControl size="small" sx={{ minWidth: 135 }}>
                        <Select
                          value={task.status}
                          disabled={updatingId === task.id}
                          onChange={(e) =>
                            handleStatusChange(
                              task,
                              Number(e.target.value) as WorkItemStatus
                            )
                          }
                          sx={{
                            borderRadius: "8px",
                            fontSize: 12,
                            bgcolor: "#FFFFFF",
                            "& .MuiOutlinedInput-notchedOutline": {
                              borderColor: "#E6E3DA",
                            },
                          }}
                        >
                          {Object.entries(statusLabels).map(([value, label]) => (
                            <MenuItem
                              key={value}
                              value={Number(value)}
                              sx={{ fontSize: 13 }}
                            >
                              {label}
                            </MenuItem>
                          ))}
                        </Select>
                      </FormControl>

                      {updatingId === task.id && (
                        <CircularProgress
                          size={20}
                          sx={{ color: "#68745B" }}
                        />
                      )}
                    </Box>
                  </Box>

                  <Typography
                    sx={{
                      fontSize: 11,
                      color: "#A99F8D",
                      mt: 2,
                    }}
                  >
                    Created on{" "}
                    {new Date(task.createdAt).toLocaleDateString()}
                  </Typography>
                </CardContent>
              </Card>
            ))}
          </Box>
        )}
      </Box>
    </Box>
  );
}

export default MyTasksPage;
