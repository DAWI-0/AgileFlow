
import { useEffect, useState } from "react";
import axios from "axios";

import {
  Alert,
  Avatar,
  Box,
  Button,
  CircularProgress,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  IconButton,
  MenuItem,
  Paper,
  Select,
  Stack,
  TextField,
  Typography,
} from "@mui/material";

import AddOutlinedIcon from "@mui/icons-material/AddOutlined";
import DeleteOutlineOutlinedIcon from "@mui/icons-material/DeleteOutlineOutlined";

import projectMemberService from "../services/projectMemberService";

import {
  ProjectRole,
  type ProjectMemberResponseDto,
} from "../types/projectMember";

interface ProjectMembersProps {
  projectId: string;
}

const normalizeRole = (role: string | number): ProjectRole => {
  if (typeof role === "number") {
    return role as ProjectRole;
  }

  const roles: Record<string, ProjectRole> = {
    ProductOwner: ProjectRole.ProductOwner,
    ScrumMaster: ProjectRole.ScrumMaster,
    Developer: ProjectRole.Developer,
    "0": ProjectRole.ProductOwner,
    "1": ProjectRole.ScrumMaster,
    "2": ProjectRole.Developer,
  };

  return roles[role] ?? ProjectRole.Developer;
};

const roleLabels: Record<ProjectRole, string> = {
  [ProjectRole.ProductOwner]: "Product Owner",
  [ProjectRole.ScrumMaster]: "Scrum Master",
  [ProjectRole.Developer]: "Developer",
};

const roles: ProjectRole[] = [
  ProjectRole.ProductOwner,
  ProjectRole.ScrumMaster,
  ProjectRole.Developer,
];

const getErrorMessage = (
  error: unknown,
  fallback: string
): string => {
  if (axios.isAxiosError(error)) {
    return (
      error.response?.data?.message ??
      error.response?.data?.title ??
      fallback
    );
  }

  return fallback;
};

export default function ProjectMembers({
  projectId,
}: ProjectMembersProps) {
  const [members, setMembers] = useState<ProjectMemberResponseDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");

  const [open, setOpen] = useState(false);
  const [userId, setUserId] = useState("");
  const [role, setRole] = useState<ProjectRole>(
    ProjectRole.Developer
  );

  const fetchMembers = async () => {
    try {
      setLoading(true);
      setError("");

      const data = await projectMemberService.getMembers(projectId);
      setMembers(data);
    } catch (error: unknown) {
      setError(
        getErrorMessage(
          error,
          "Impossible de charger les membres du projet."
        )
      );
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    void fetchMembers();
  }, [projectId]);

  const handleAddMember = async () => {
    if (!userId.trim()) {
      setError("Veuillez saisir l'identifiant de l'utilisateur.");
      return;
    }

    try {
      setSaving(true);
      setError("");

      await projectMemberService.addMember(projectId, {
        userId: userId.trim(),
        role,
      });

      setOpen(false);
      setUserId("");
      setRole(ProjectRole.Developer);

      await fetchMembers();
    } catch (error: unknown) {
      setError(
        getErrorMessage(
          error,
          "Impossible d'ajouter ce membre."
        )
      );
    } finally {
      setSaving(false);
    }
  };

  const handleRoleChange = async (
    member: ProjectMemberResponseDto,
    newRole: ProjectRole
  ) => {
    try {
      setError("");

      await projectMemberService.updateMemberRole(
        projectId,
        member.id,
        {
          userId: member.userId,
          role: newRole,
        }
      );

      await fetchMembers();
    } catch (error: unknown) {
      setError(
        getErrorMessage(
          error,
          "Impossible de modifier le rôle de ce membre."
        )
      );
    }
  };

  const handleRemoveMember = async (memberId: string) => {
    if (!window.confirm("Voulez-vous vraiment supprimer ce membre ?")) {
      return;
    }

    try {
      setError("");

      await projectMemberService.removeMember(projectId, memberId);

      await fetchMembers();
    } catch (error: unknown) {
      setError(
        getErrorMessage(
          error,
          "Impossible de supprimer ce membre."
        )
      );
    }
  };

  if (loading) {
    return (
      <Box
        sx={{
          display: "flex",
          justifyContent: "center",
          py: 5,
        }}
      >
        <CircularProgress />
      </Box>
    );
  }

  return (
    <Stack spacing={3}>
      <Box
        sx={{
          display: "flex",
          justifyContent: "space-between",
          alignItems: "center",
          flexWrap: "wrap",
          gap: 2,
        }}
      >
        <Box>
          <Typography
            variant="h6"
            sx={{
              fontWeight: 700,
              color: "#292923",
            }}
          >
            Project Members
          </Typography>

          <Typography
            variant="body2"
            sx={{ color: "#77766D" }}
          >
            Manage the people working on this project.
          </Typography>
        </Box>

        <Button
          variant="contained"
          startIcon={<AddOutlinedIcon />}
          onClick={() => {
            setError("");
            setOpen(true);
          }}
          sx={{
            bgcolor: "#68745B",
            "&:hover": { bgcolor: "#56634A" },
            textTransform: "none",
            borderRadius: 2,
          }}
        >
          Add member
        </Button>
      </Box>

      {error && (
        <Alert
          severity="error"
          onClose={() => setError("")}
        >
          {error}
        </Alert>
      )}

      {members.length === 0 ? (
        <Paper
          elevation={0}
          sx={{
            p: 4,
            textAlign: "center",
            bgcolor: "#FFFFFF",
            border: "1px solid #E6E3DA",
            borderRadius: 3,
          }}
        >
          <Typography sx={{ color: "#77766D" }}>
            No members have been added to this project yet.
          </Typography>
        </Paper>
      ) : (
        <Stack spacing={1.5}>
          {members.map((member) => {
            const initials =
              `${member.firstName.charAt(0)}${member.lastName.charAt(0)}`.toUpperCase();

            const memberRole = normalizeRole(member.role);

            return (
              <Paper
                key={member.id}
                elevation={0}
                sx={{
                  p: 2,
                  border: "1px solid #E6E3DA",
                  borderRadius: 3,
                  bgcolor: "#FFFFFF",
                }}
              >
                <Stack
                  direction={{ xs: "column", sm: "row" }}
                  spacing={2}
                  sx={{
                    alignItems: {
                      xs: "flex-start",
                      sm: "center",
                    },
                    justifyContent: "space-between",
                  }}
                >
                  <Stack
                    direction="row"
                    spacing={2}
                    sx={{ alignItems: "center" }}
                  >
                    <Avatar
                      sx={{
                        bgcolor: "#DCE3D4",
                        color: "#56634A",
                        fontWeight: 700,
                      }}
                    >
                      {initials}
                    </Avatar>

                    <Box>
                      <Typography
                        sx={{
                          fontWeight: 600,
                          color: "#292923",
                        }}
                      >
                        {member.firstName} {member.lastName}
                      </Typography>

                      <Typography
                        variant="body2"
                        sx={{ color: "#77766D" }}
                      >
                        {member.email}
                      </Typography>
                    </Box>
                  </Stack>

                  <Stack
                    direction="row"
                    spacing={1}
                    sx={{
                      alignItems: "center",
                      width: { xs: "100%", sm: "auto" },
                    }}
                  >
                    <Select
                      size="small"
                      value={memberRole}
                      onChange={(event) =>
                        void handleRoleChange(
                          member,
                          Number(event.target.value) as ProjectRole
                        )
                      }
                      sx={{ minWidth: 150 }}
                    >
                      {roles.map((value) => (
                        <MenuItem key={value} value={value}>
                          {roleLabels[value]}
                        </MenuItem>
                      ))}
                    </Select>

                    <IconButton
                      color="error"
                      onClick={() =>
                        void handleRemoveMember(member.id)
                      }
                      aria-label="Remove member"
                    >
                      <DeleteOutlineOutlinedIcon />
                    </IconButton>
                  </Stack>
                </Stack>
              </Paper>
            );
          })}
        </Stack>
      )}

      <Dialog
        open={open}
        onClose={() => !saving && setOpen(false)}
        fullWidth
        maxWidth="sm"
      >
        <DialogTitle>Add project member</DialogTitle>

        <DialogContent>
          <Stack spacing={2} sx={{ mt: 1 }}>
            <TextField
              label="User ID"
              value={userId}
              onChange={(event) => setUserId(event.target.value)}
              fullWidth
              required
              helperText="Enter the user's GUID."
            />

            <Select
              fullWidth
              value={role}
              onChange={(event) =>
                setRole(
                  Number(event.target.value) as ProjectRole
                )
              }
            >
              {roles.map((value) => (
                <MenuItem key={value} value={value}>
                  {roleLabels[value]}
                </MenuItem>
              ))}
            </Select>
          </Stack>
        </DialogContent>

        <DialogActions sx={{ p: 2 }}>
          <Button
            onClick={() => setOpen(false)}
            disabled={saving}
            sx={{ textTransform: "none" }}
          >
            Cancel
          </Button>

          <Button
            variant="contained"
            onClick={() => void handleAddMember()}
            disabled={saving}
            sx={{
              bgcolor: "#68745B",
              "&:hover": { bgcolor: "#56634A" },
              textTransform: "none",
            }}
          >
            {saving ? (
              <CircularProgress size={22} color="inherit" />
            ) : (
              "Add member"
            )}
          </Button>
        </DialogActions>
      </Dialog>
    </Stack>
  );
}
