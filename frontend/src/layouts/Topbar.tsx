
import {
  Box,
  IconButton,
  InputAdornment,
  TextField,
  Typography,
} from "@mui/material";

import SearchOutlinedIcon from "@mui/icons-material/SearchOutlined";
import NotificationsNoneOutlinedIcon from "@mui/icons-material/NotificationsNoneOutlined";

import { useAuth } from "../context/AuthContext";

function Topbar() {
  const { user } = useAuth();

  return (
    <Box
      sx={{
        display: "flex",
        alignItems: "center",
        justifyContent: "space-between",
        gap: 2,
        mb: 4,
        flexWrap: "wrap",
      }}
    >
      <Box>
        <Typography
          sx={{
            fontSize: 12,
            color: "#A99F8D",
            mb: 0.5,
          }}
        >
          WORKSPACE / OVERVIEW
        </Typography>

        <Typography
          sx={{
            fontFamily: "Manrope, sans-serif",
            fontSize: 22,
            fontWeight: 800,
            color: "#292923",
          }}
        >
          Good day, {user?.firstName}
        </Typography>
      </Box>

      <Box sx={{ display: "flex", alignItems: "center", gap: 1.5 }}>
        <TextField
          placeholder="Search anything..."
          size="small"
          sx={{
            width: { xs: "100%", sm: 230 },
            "& .MuiOutlinedInput-root": {
              bgcolor: "#FFFFFF",
              borderRadius: "10px",
              fontSize: 13,
              "& fieldset": {
                borderColor: "#E6E3DA",
              },
            },
          }}
          slotProps={{
            input: {
              startAdornment: (
                <InputAdornment position="start">
                  <SearchOutlinedIcon sx={{ fontSize: 19, color: "#A99F8D" }} />
                </InputAdornment>
              ),
            },
          }}
        />

        <IconButton
          sx={{
            width: 40,
            height: 40,
            bgcolor: "#FFFFFF",
            border: "1px solid #E6E3DA",
            borderRadius: "10px",
            color: "#77766D",
          }}
        >
          <NotificationsNoneOutlinedIcon />
        </IconButton>
      </Box>
    </Box>
  );
}

export default Topbar;
