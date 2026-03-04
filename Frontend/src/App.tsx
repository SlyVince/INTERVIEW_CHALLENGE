import React from 'react';
import { CssBaseline, Container, Box, Typography } from '@mui/material';
import ProductSearch from './components/ProductSearch';

const App: React.FC = () => {
  return (
    <>
      <CssBaseline />
      <Container maxWidth="lg">
        <Box sx={{ my: 4 }}>
          <Typography variant="h3" component="h1" gutterBottom align="center">
            Product Search Portal
          </Typography>
          <Typography variant="subtitle1" gutterBottom align="center" color="text.secondary">
            Interview Challenge
          </Typography>
          <ProductSearch />
        </Box>
      </Container>
    </>
  );
};

export default App;
