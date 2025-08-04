import React from 'react';
import { Box, Card, CardContent, Typography, Chip, Stack, Divider } from '@mui/material';
import { useAuth } from '@/lib/contexts/auth-context';
import { useAuthUtils, getUserPermissionsList } from '@/lib/hooks/use-auth-utils';
import { SisCatPermisos, getPermissionName } from '@/lib/api/services/auth-service';

/**
 * Componente de demostración para mostrar los permisos del usuario
 * Útil para debugging y verificar que el sistema de permisos funciona correctamente
 */
export function PermissionDemo() {
  const { user } = useAuth();
  const { isAdmin, hasSpecificPermission, getUserInfo } = useAuthUtils();

  if (!user) {
    return (
      <Card sx={{ maxWidth: 600, margin: 2 }}>
        <CardContent>
          <Typography variant="h6" color="error">
            No hay usuario autenticado
          </Typography>
        </CardContent>
      </Card>
    );
  }

  const userInfo = getUserInfo();
  const allPermissions = getUserPermissionsList(user.userPermissions);

  return (
    <Card sx={{ maxWidth: 600, margin: 2 }}>
      <CardContent>
        <Typography variant="h5" gutterBottom color="primary">
          Información del Usuario
        </Typography>
        
        <Box sx={{ mb: 2 }}>
          <Typography variant="subtitle1" fontWeight="bold">
            Usuario: {userInfo?.name}
          </Typography>
          <Typography variant="body2" color="text.secondary">
            Año Fiscal: {userInfo?.annoFiscal}
          </Typography>
          <Typography variant="body2" color="text.secondary">
            Permisos Principales: {userInfo?.permissionName}
          </Typography>
        </Box>

        <Divider sx={{ my: 2 }} />

        <Typography variant="h6" gutterBottom>
          Estado de Permisos
        </Typography>
        
        <Stack spacing={1} sx={{ mb: 2 }}>
          <Chip 
            label={`🔑 Administrador: ${isAdmin() ? 'Sí' : 'No'}`}
            color={isAdmin() ? 'error' : 'default'}
            variant={isAdmin() ? 'filled' : 'outlined'}
          />
          {isAdmin() && (
            <Chip 
              label="⚡ ACCESO TOTAL - Todos los permisos habilitados automáticamente"
              color="warning"
              variant="filled"
              sx={{ fontWeight: 'bold' }}
            />
          )}
          <Chip 
            label={`📊 Reportes: ${hasSpecificPermission(SisCatPermisos.Reportes) ? 'Sí' : 'No'}`}
            color={hasSpecificPermission(SisCatPermisos.Reportes) ? 'success' : 'default'}
            variant={hasSpecificPermission(SisCatPermisos.Reportes) ? 'filled' : 'outlined'}
          />
          <Chip 
            label={`🗺️ Cartografía: ${hasSpecificPermission(SisCatPermisos.Cartografia) ? 'Sí' : 'No'}`}
            color={hasSpecificPermission(SisCatPermisos.Cartografia) ? 'success' : 'default'}
            variant={hasSpecificPermission(SisCatPermisos.Cartografia) ? 'filled' : 'outlined'}
          />
          <Chip 
            label={`🏗️ Modificar: ${hasSpecificPermission(SisCatPermisos.Modificar) ? 'Sí' : 'No'}`}
            color={hasSpecificPermission(SisCatPermisos.Modificar) ? 'success' : 'default'}
            variant={hasSpecificPermission(SisCatPermisos.Modificar) ? 'filled' : 'outlined'}
          />
        </Stack>

        <Divider sx={{ my: 2 }} />

        <Typography variant="h6" gutterBottom>
          Permisos Activos ({allPermissions.length})
        </Typography>
        
        {isAdmin() && (
          <Typography variant="body2" color="warning.main" sx={{ mb: 1, fontWeight: 'bold' }}>
            ⚠️ Como administrador, tienes acceso automático a TODAS las funcionalidades del sistema
          </Typography>
        )}
        
        <Box sx={{ display: 'flex', flexWrap: 'wrap', gap: 0.5 }}>
          {allPermissions.length > 0 ? (
            allPermissions.map((permission, index) => (
              <Chip 
                key={index}
                label={permission}
                size="small"
                color={permission.includes('ADMINISTRADOR') ? 'error' : 'primary'}
                variant={permission.includes('ADMINISTRADOR') ? 'filled' : 'outlined'}
                sx={permission.includes('ADMINISTRADOR') ? { fontWeight: 'bold' } : {}}
              />
            ))
          ) : (
            <Typography variant="body2" color="text.secondary">
              Sin permisos específicos
            </Typography>
          )}
        </Box>

        <Divider sx={{ my: 2 }} />

        <Typography variant="caption" color="text.secondary">
          Valor numérico de permisos: {user.userPermissions}
        </Typography>
      </CardContent>
    </Card>
  );
}

export default PermissionDemo;