UPDATE AspNetUserRoles SET RoleId = 'role-admin' WHERE UserId = (SELECT Id FROM AspNetUsers WHERE Email = 'admin@hospital.cz');
