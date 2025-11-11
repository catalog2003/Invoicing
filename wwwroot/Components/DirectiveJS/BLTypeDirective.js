angular.module('Invoicing').directive('bltype', function () {
    return {
        restrict: 'E',
        scope: {
            onSuccess: '&'
        },
        templateUrl: '/Components/Html/BLTypeModel.html',
        controller: function ($scope, $http) {

            // Open Modal
            $scope.openBLTypeModal = function (model = null) {
                $scope.isEditing = !!model;
                $scope.currentBLType = model ? angular.copy(model) : {};
                $('#BLTypeDetailsModal').modal('show');
            };

            // Save
            $scope.BLTypeSave = function () {
                const url = $scope.isEditing
                    ? '/Master/UpdateBLType/' + $scope.currentBLType.id
                    : '/Master/CreateBLType';

                $http.post(url, $scope.currentBLType).then(function (response) {
                    if (response.data.success) {
                        toastr.success('BL Type Added');
                        $scope.onSuccess();
                        $('#BLTypeDetailsModal').modal('hide');
                    } else {
                        toastr.error(response.data.message || 'Failed to add BL Type');
                    }
                }, function () {
                    toastr.error('Error while adding');
                });
            };
        },
        link: function (scope, element, attrs, ctrl) {
            if (attrs.trigger) {
                scope.$parent[attrs.trigger] = function (data) {
                    scope.openBLTypeModal(data);
                };
            }
        }
    };
});
